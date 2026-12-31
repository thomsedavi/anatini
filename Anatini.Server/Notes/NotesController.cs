using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Notes;
using Anatini.Server.Images.Services;
using Anatini.Server.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Notes
{
    [ApiController]
    [Route("api/notes")]
    public class NotesController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetNotes([FromQuery] NotesQuery notesQuery)
        {
            var notesQueryable = Context.Notes.AsQueryable();

            notesQueryable = notesQueryable
                .AsNoTracking()
                .Include(note => note.Profile)
                    .ThenInclude(profile => profile!.Images);

            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                notesQueryable = notesQueryable
                    .Include(note => note.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId))
                    .Include(note => note.Profile)
                        .ThenInclude(profile => profile!.ReceivedProfileRelationships.Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == requesterProfileId))
                    .ApplyFilters(requesterProfileId, notesQuery: notesQuery);
            }
            else
            {
                notesQueryable = notesQueryable
                    .ApplyFilters();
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
                .Select(IsAuthenticated ? NoteWithProfileDto.ProjectionWithRelationships : NoteWithProfileDto.Projection)
                .ToListAsync();

            if (notes == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(notes.Select(note => note.ToNoteResultAsync(BlobService))));
        }
    }
}
