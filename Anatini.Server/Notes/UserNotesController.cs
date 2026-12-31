using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Entities.Extensions;
using Anatini.Server.Dtos.Notes;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Notes
{
    [ApiController]
    [Route("api/users/{userHandle}/notes")]
    public class UserNotesController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpPost]
        [Authorize(Policy = "IsTrusted")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostNote(string userHandle, [FromForm] CreateNote createNote) => await UsingProfileSummaryDtoAsync<User>(userHandle, async (profileSummary) =>
        {
            var validationResult = HtmlContentService.ValidateAndNormalizeHtml(createNote.Body);

            if (validationResult.ErrorMessage != null)
            {
                return BadRequest(new { error = validationResult.ErrorMessage });
            }
            else if (validationResult.SanitizedHtml == null)
            {
                return BadRequest(new { error = "Unknown error" });
            }

            var note = Context.AddProfileNoteAsync(validationResult.SanitizedHtml, createNote.Visibility, profileSummary.Id, createNote.Status ?? Status.Published, DateTime.UtcNow, NormalizeHandleOrNull(createNote.Handle), createNote.PublishedAtNz);

            await Context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNote), new { userHandle = profileSummary.Handle, noteHandle = note.Handle }, await NoteDto.FromEntity(note).ToNoteResultAsync(BlobService, noteProfileSummary: profileSummary));
        }, new ContextSettings { AccessRequired = true });

        [Authorize]
        [HttpGet]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetNotes(string userHandle, [FromQuery] NotesQuery notesQuery) => await UsingProfileSummaryDtoAsync<User>(userHandle, async (profileSummary) =>
        {
            var notesQueryable = Context.Notes.AsQueryable();

            notesQueryable = notesQueryable.AsNoTracking();

            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                notesQueryable = notesQueryable
                    .Include(note => note.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId));

                notesQueryable = notesQueryable
                    .ApplyFilters(requesterProfileId, notesQuery: notesQuery, notesProfileId: profileSummary.Id);
            }
            else
            {
                notesQueryable = notesQueryable
                    .ApplyFilters(notesProfileId: profileSummary.Id);
            }

            if (notesQuery.LastPublishedAtNz.HasValue && notesQuery.LastNoteId.HasValue)
            {
                notesQueryable = notesQueryable
                    .Where(note => note.PublishedAtUtc < notesQuery.LastPublishedAtNz.Value.ConvertNzToUtc() || (note.PublishedAtUtc == notesQuery.LastPublishedAtNz.Value.ConvertNzToUtc() && note.Id < notesQuery.LastNoteId.Value));
            }

            var notes = await notesQueryable
                .OrderByDescending(note => note.PublishedAtUtc)
                .ThenByDescending(note => note.Id)
                .Take(notesQuery.PageSize ?? 10)
                .Select(IsAuthenticated ? NoteDto.ProjectionWithRelationships : NoteDto.Projection)
                .ToListAsync();

            if (notes == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(notes.Select(note => note.ToNoteResultAsync(BlobService, noteProfileSummary: profileSummary))));
        });

        [Authorize]
        [HttpPatch("{noteHandle}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchNote(string userHandle, string noteHandle, [FromForm] UpdateNote updateNote) => await UsingProfileContentAsync<User, Note>(userHandle, noteHandle, async (note, _) =>
        {
            if (updateNote.Body != null)
            {
                var validationResult = HtmlContentService.ValidateAndNormalizeHtml(updateNote.Body);

                if (validationResult.ErrorMessage != null)
                {
                    return BadRequest(new { error = validationResult.ErrorMessage });
                }
                else if (validationResult.SanitizedHtml == null)
                {
                    return BadRequest(new { error = "Unknown error" });
                }

                note.Body = validationResult.SanitizedHtml;
            }

            if (updateNote.PublishedAtNz.HasValue)
            {
                note.PublishedAtUtc = updateNote.PublishedAtNz.Value.ConvertNzToUtc();
            }

            note.UpdatedAtUtc = DateTime.UtcNow;

            await Context.SaveChangesAsync();

            return NoContent();
        }, new ContextSettings { AccessRequired = true, AsNoTracking = false });

        [HttpGet("{noteHandle}")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetNote(string userHandle, string noteHandle) => await UsingProfileNoteDtoAsync<User>(userHandle, noteHandle, async (note, noteUser) =>
        {
            return Ok(await note.ToNoteResultAsync(BlobService, noteProfileSummary: noteUser));
        });

        [Authorize]
        [HttpPost("{noteHandle}/bookmark")]
        public async Task<IActionResult> PostNoteBookmark(string userHandle, string noteHandle) => await UsingProfileContentAsync<User, Note>(userHandle, noteHandle, async (note, _) =>
        {
            return await AddContentRelationship(note.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{noteHandle}/bookmark")]
        public async Task<IActionResult> DeleteNoteBookmark(string userHandle, string noteHandle) => await UsingProfileContentAsync<User, Note>(userHandle, noteHandle, async (note, _) =>
        {
            return await DeleteContentRelationship(note.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{noteHandle}/like")]
        public async Task<IActionResult> PostNoteLike(string userHandle, string noteHandle) => await UsingProfileContentAsync<User, Note>(userHandle, noteHandle, async (note, _) =>
        {
            return await AddContentRelationship(note.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{noteHandle}/like")]
        public async Task<IActionResult> DeleteNoteLike(string userHandle, string noteHandle) => await UsingProfileContentAsync<User, Note>(userHandle, noteHandle, async (note, _) =>
        {
            return await DeleteContentRelationship(note.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{noteHandle}/hide")]
        public async Task<IActionResult> PostNoteHide(string userHandle, string noteHandle) => await UsingProfileContentAsync<User, Note>(userHandle, noteHandle, async (note, _) =>
        {
            return await AddContentRelationship(note.Id, ProfileContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{noteHandle}/hide")]
        public async Task<IActionResult> DeleteNoteHide(string userHandle, string noteHandle) => await UsingProfileContentAsync<User, Note>(userHandle, noteHandle, async (note, _) =>
        {
            return await DeleteContentRelationship(note.Id, ProfileContentRelationshipLabel.IsHidden);
        });
    }
}
