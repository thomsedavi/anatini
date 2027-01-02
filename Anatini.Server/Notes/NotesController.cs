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

            var selector = NoteWithProfileDto.Projection;

            if (TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                notesQueryable = notesQueryable
                    .ApplyFilters(requesterProfileId, notesQuery: notesQuery);

                selector = NoteWithProfileDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId);
            }
            else
            {
                notesQueryable = notesQueryable
                    .ApplyFilters(notesQuery: notesQuery);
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
                .Select(selector)
                .ToListAsync();

            if (notes == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(notes.Select(note => note.ToNoteResultAsync(BlobService))));
        }
    }
}
