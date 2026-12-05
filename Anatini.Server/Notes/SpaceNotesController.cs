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
    [Route("api/spaces/{spaceHandle}/notes")]
    public class SpaceNotesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IBlobService blobService) : AnatiniControllerBase(context, userManager, blobService)
    {
        [HttpGet]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetNotes(string spaceHandle, [FromQuery] NotesQuery notesQuery) => await UsingSpaceDtoAsync(spaceHandle, async (notesSpace) =>
        {
            var notesQueryable = Context.Notes.AsQueryable();

            notesQueryable = notesQueryable.AsNoTracking();

            if (TryGetUserId(out Guid sourceUserId))
            {
                notesQueryable = notesQueryable
                    .Include(note => note.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId))
                    .Include(note => note.Space).ThenInclude(space => space!.UserRelationships.Where(userSpaceRelationship => userSpaceRelationship.SourceUserId == sourceUserId));

                notesQueryable = ApplyNotesFilters(notesQueryable, sourceUserId, notesQuery: notesQuery, notesSpaceId: notesSpace.Id);
            }
            else
            {
                notesQueryable = ApplyNotesFilters(notesQueryable, notesSpaceId: notesSpace.Id);
            }

            if (notesQuery.LastPublishedAtNz.HasValue && notesQuery.LastNoteId.HasValue)
            {
                notesQueryable = notesQueryable.Where(note => note.PublishedAtUtc < notesQuery.LastPublishedAtNz.Value.ConvertNzToUtc() || (note.PublishedAtUtc == notesQuery.LastPublishedAtNz.Value.ConvertNzToUtc() && note.Id < notesQuery.LastNoteId.Value));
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

            return Ok(await Task.WhenAll(notes.Select(note => note.ToNoteResultAsync(UserIdOrNull, BlobService, noteSpace: notesSpace))));
        });

        [Authorize]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostNote(string spaceHandle, [FromForm] CreateNote createNote) => await UsingSpaceDtoAsync(spaceHandle, async (noteSpace) =>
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

            var note = Context.AddSpaceNoteAsync(validationResult.SanitizedHtml, createNote.Visibility, noteSpace.Id, createNote.Status ?? Status.Published, DateTime.UtcNow, NormalizeHandleOrNull(createNote.Handle));

            await Context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNote), new { spaceId = noteSpace.Id, noteId = note.Id }, await NoteDto.FromEntity(note).ToNoteResultAsync(UserIdOrNull, BlobService, noteSpace: noteSpace));
        }, new ContextSettings { AccessRequired = true });

        [Authorize]
        [HttpPatch("{noteHandle}")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchNote(string spaceHandle, string noteHandle, [FromForm] UpdateNote updateNote) => await UsingSpaceContentAsync<Note>(spaceHandle, noteHandle, async (note, noteSpace) =>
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

            return Ok(await NoteDto.FromEntity(note).ToNoteResultAsync(UserIdOrNull, BlobService, noteSpace: noteSpace));
        }, new ContextSettings { AccessRequired = true, AsNoTracking = false });

        [HttpGet("{noteHandle}")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetNote(string spaceHandle, string noteHandle) => await UsingSpaceContentDtoAsync<Note, NoteDto>(spaceHandle, noteHandle, async (note, noteSpace) =>
        {
            return Ok(await note.ToNoteResultAsync(UserIdOrNull, BlobService, noteSpace: noteSpace));
        }, new ContextSettings { IncludeRelationships = true });


        [Authorize]
        [HttpPost("{noteHandle}/bookmark")]
        public async Task<IActionResult> PostNoteBookmark(string spaceHandle, string noteHandle) => await UsingSpaceContentAsync<Note>(spaceHandle, noteHandle, async (note, _) =>
        {
            return await AddContentRelationship(note.Id, UserContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{noteHandle}/bookmark")]
        public async Task<IActionResult> DeleteNoteBookmark(string spaceHandle, string noteHandle) => await UsingSpaceContentAsync<Note>(spaceHandle, noteHandle, async (note, _) =>
        {
            return await DeleteContentRelationship(note.Id, UserContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{noteHandle}/like")]
        public async Task<IActionResult> PostNoteLike(string spaceHandle, string noteHandle) => await UsingSpaceContentAsync<Note>(spaceHandle, noteHandle, async (note, _) =>
        {
            return await AddContentRelationship(note.Id, UserContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{noteHandle}/like")]
        public async Task<IActionResult> DeleteNoteLike(string spaceHandle, string noteHandle) => await UsingSpaceContentAsync<Note>(spaceHandle, noteHandle, async (note, _) =>
        {
            return await DeleteContentRelationship(note.Id, UserContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{noteHandle}/hide")]
        public async Task<IActionResult> PostNoteHide(string spaceHandle, string noteHandle) => await UsingSpaceContentAsync<Note>(spaceHandle, noteHandle, async (note, _) =>
        {
            return await AddContentRelationship(note.Id, UserContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{noteHandle}/hide")]
        public async Task<IActionResult> DeleteNoteHide(string spaceHandle, string noteHandle) => await UsingSpaceContentAsync<Note>(spaceHandle, noteHandle, async (note, _) =>
        {
            return await DeleteContentRelationship(note.Id, UserContentRelationshipLabel.IsHidden);
        });
    }
}
