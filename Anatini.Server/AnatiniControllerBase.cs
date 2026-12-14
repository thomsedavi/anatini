using System.Security.Claims;
using Anatini.Server.Common;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Dtos.Events;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Enums;
using Anatini.Server.Events;
using Anatini.Server.Expressions;
using Anatini.Server.Images.Services;
using Anatini.Server.Notes;
using Anatini.Server.Utils;
using Anatini.Server.Works;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using UnreachableException = System.Diagnostics.UnreachableException;

namespace Anatini.Server
{
    public class AnatiniControllerBase(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IBlobService blobService) : ControllerBase
    {
        public bool IsAuthenticated => User.Identity?.IsAuthenticated ?? false;
        private IActionResult CannotReadResponse() => IsAuthenticated ? Forbid() : Unauthorized();

        public ApplicationDbContext Context => context;
        public UserManager<ApplicationUser> UserManager => userManager;
        public IBlobService BlobService => blobService;
        private IAuthorizationService AuthorizationService => HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
        public Guid? UserIdOrNull => TryGetUserId(out Guid userId) ? userId : null;

        [NonAction]
        public bool TryGetUserId(out Guid userId) => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
        [NonAction]
        public string NormalizeHandle(string handle) => handle.ToLower();
        [NonAction]
        public string? NormalizeHandleOrNull(string? handle) => handle != null ? NormalizeHandle(handle) : null;
        [NonAction]
        public string NormalizeName(string name) => userManager.NormalizeName(name);
        [NonAction]
        public string NormalizeEmail(string email) => userManager.NormalizeEmail(email);

        [NonAction]
        public async Task<IActionResult> UsingAccountDtoAsync(Func<UserDto, Task<IActionResult>> accountFunction)
        {
            var usersQueryable = context.Users.AsQueryable();

            usersQueryable = usersQueryable.AsNoTracking();

            usersQueryable = usersQueryable.Include(user => user.Images);
            usersQueryable = usersQueryable.Include(user => user.SpaceRelationships.Where(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned)).ThenInclude(userSpaceRelationship => userSpaceRelationship.TargetSpace);

            if (TryGetUserId(out Guid userId))
            {
                var user = await usersQueryable
                    .Select(UserDto.Projection)
                    .FirstOrDefaultAsync(user => user.Id == userId);

                if (user == null)
                {
                    return Problem();
                }

                return await accountFunction(user);
            }

            return Unauthorized();
        }

        [NonAction]
        public async Task<IActionResult> UsingUserDtoAsync(string userHandle, Func<UserDto, Task<IActionResult>> userFunction, ContextSettings? settings = null)
        {
            var usersQueryable = context.Users.AsQueryable();

            usersQueryable = usersQueryable.AsNoTracking();

            if (settings != null)
            {
                if (settings.IncludeImages)
                {
                    usersQueryable = usersQueryable.Include(user => user.Images);
                }

                if (settings.IncludeRelationships && TryGetUserId(out Guid sourceUserId))
                {
                    usersQueryable = usersQueryable.Include(user => user.ReceivedUserRelationships.Where(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId));
                }
            }

            if (Guid.TryParse(userHandle, out Guid userId))
            {
                usersQueryable = usersQueryable.Where(user => user.Id == userId);
            }
            else
            {
                var normalizedUserHandle = NormalizeHandle(userHandle);

                usersQueryable = usersQueryable.Where(user => user.Handle == normalizedUserHandle || user.Handles.Any(handle => handle.Handle == normalizedUserHandle));
            }

            var userResult = await usersQueryable
                .Select(IsAuthenticated ? UserDto.ProjectionWithRelationships : UserDto.Projection)
                .FirstOrDefaultAsync();

            if (userResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(userResult.Visibility))
            {
                return await userFunction(userResult);
            }

            return CannotReadResponse();
        }

        [NonAction]
        public async Task<IActionResult> UsingUserSummaryDtoAsync(string userHandle, Func<UserSummaryDto, Task<IActionResult>> userFunction, ContextSettings? settings = null)
        {
            var usersQueryable = context.Users.AsQueryable();

            usersQueryable = usersQueryable.AsNoTracking();

            if (settings != null)
            {
                if (settings.IncludeImages)
                {
                    usersQueryable = usersQueryable.Include(user => user.Images);
                }

                if (settings.IncludeRelationships && TryGetUserId(out Guid sourceUserId))
                {
                    usersQueryable = usersQueryable.Include(user => user.ReceivedUserRelationships.Where(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId));
                }
            }

            if (Guid.TryParse(userHandle, out Guid userId))
            {
                usersQueryable = usersQueryable.Where(user => user.Id == userId);
            }
            else
            {
                var normalizedUserHandle = NormalizeHandle(userHandle);

                usersQueryable = usersQueryable.Where(user => user.Handle == normalizedUserHandle || user.Handles.Any(handle => handle.Handle == normalizedUserHandle));
            }

            var userResult = await usersQueryable
                .Select(IsAuthenticated ? UserSummaryDto.ProjectionWithRelationships : UserSummaryDto.Projection)
                .FirstOrDefaultAsync();

            if (userResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(userResult.Visibility))
            {
                return await userFunction(userResult);
            }

            return CannotReadResponse();
        }

        [NonAction]
        public async Task<IActionResult> UsingUserAsync(string userHandle, Func<ApplicationUser, Task<IActionResult>> userFunction, ContextSettings? settings = null)
        {
            ApplicationUser? userResult;

            var usersQueryable = context.Users.AsQueryable();

            if (settings != null)
            {
                if (settings.AsNoTracking)
                {
                    usersQueryable = usersQueryable.AsNoTracking();
                }

                if (settings.IncludeImages)
                {
                    usersQueryable = usersQueryable.Include(user => user.Images);
                }

                if (settings.IncludeRelationships && TryGetUserId(out Guid sourceUserId))
                {
                    usersQueryable = usersQueryable.Include(user => user.ReceivedUserRelationships.Where(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId));
                }
            }

            if (Guid.TryParse(userHandle, out Guid userId))
            {
                userResult = await usersQueryable.FirstOrDefaultAsync(user => user.Id == userId);
            }
            else
            {
                var normalizedUserHandle = NormalizeHandle(userHandle);

                userResult = await usersQueryable.FirstOrDefaultAsync(user => user.Handle == normalizedUserHandle || user.Handles.Any(handle => handle.Handle == normalizedUserHandle));
            }

            if (userResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteUserAsync(userResult))
                {
                    return await userFunction(userResult);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(userResult.Visibility))
            {
                return await userFunction(userResult);
            }

            return CannotReadResponse();
        }

        [NonAction]
        public async Task<IActionResult> UsingSpaceDtoAsync(string spaceHandle, Func<SpaceSummaryDto, Task<IActionResult>> spaceFunction, ContextSettings? settings = null)
        {
            var spacesQueryable = context.Spaces.AsQueryable();

            spacesQueryable = spacesQueryable
                .AsNoTracking()
                .Include(space => space.Settings);

            if (settings != null)
            {
                if (settings.IncludeImages)
                {
                    spacesQueryable = spacesQueryable.Include(space => space.Images);
                }

                if (settings.IncludeRelationships && TryGetUserId(out Guid sourceUserId))
                {
                    spacesQueryable = spacesQueryable.Include(space => space.UserRelationships.Where(userSpaceRelationship => userSpaceRelationship.SourceUserId == sourceUserId));
                }
            }

            if (Guid.TryParse(spaceHandle, out Guid spaceId))
            {
                spacesQueryable = spacesQueryable.Where(space => space.Id == spaceId);
            }
            else
            {
                var normalizedSpaceHandle = NormalizeHandle(spaceHandle);

                spacesQueryable = spacesQueryable.Where(space => space.Handle == normalizedSpaceHandle || space.Handles.Any(handle => handle.Handle == normalizedSpaceHandle));
            }

            var spaceResult = await spacesQueryable
                .Select(IsAuthenticated ? SpaceSummaryDto.ProjectionWithRelationships : SpaceSummaryDto.Projection)
                .FirstOrDefaultAsync();

            if (spaceResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(spaceResult.Visibility))
            {
                return await spaceFunction(spaceResult);
            }

            return CannotReadResponse();
        }

        [NonAction]
        public async Task<IActionResult> UsingSpaceAsync(string spaceHandle, Func<Space, Task<IActionResult>> spaceFunction, ContextSettings? settings = null)
        {
            Space? spaceResult;

            var spacesQueryable = context.Spaces.AsQueryable();

            spacesQueryable = spacesQueryable.Include(space => space.Settings);

            if (settings != null)
            {
                if (settings.AsNoTracking)
                {
                    spacesQueryable = spacesQueryable.AsNoTracking();
                }

                if (settings.IncludeImages)
                {
                    spacesQueryable = spacesQueryable.Include(space => space.Images);
                }

                if (settings.IncludeRelationships && TryGetUserId(out Guid sourceUserId))
                {
                    spacesQueryable = spacesQueryable.Include(space => space.UserRelationships.Where(userSpaceRelationship => userSpaceRelationship.SourceUserId == sourceUserId));
                }
            }

            if (Guid.TryParse(spaceHandle, out Guid spaceId))
            {
                spaceResult = await spacesQueryable.FirstOrDefaultAsync(space => space.Id == spaceId);
            }
            else
            {
                var normalizedSpaceHandle = NormalizeHandle(spaceHandle);

                spaceResult = await spacesQueryable.FirstOrDefaultAsync(space => space.Handle == normalizedSpaceHandle || space.Handles.Any(handle => handle.Handle == normalizedSpaceHandle));
            }

            if (spaceResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteSpaceAsync(spaceResult))
                {
                    return await spaceFunction(spaceResult);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(spaceResult.Visibility))
            {
                return await spaceFunction(spaceResult);
            }

            return CannotReadResponse();
        }

        [NonAction]
        public async Task<IActionResult> UsingContentAsync<T>(Guid contentId, Func<T, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where T : Content
        {
            T? contentResult;

            var contentsQueryable = context.Contents.OfType<T>();

            if (settings?.AsNoTracking ?? true)
            {
                contentsQueryable = contentsQueryable.AsNoTracking();
            }

            contentsQueryable = contentsQueryable.Include(content => content.User);
            contentsQueryable = contentsQueryable.Include(content => content.Space);

            contentResult = await contentsQueryable.FirstOrDefaultAsync(content => content.Id == contentId);

            if (contentResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (contentResult.User != null && await CanWriteUserAsync(contentResult.User))
                {
                    return await contentFunction(contentResult);
                }
                else if (contentResult.Space != null && await CanWriteSpaceAsync(contentResult.Space))
                {
                    return await contentFunction(contentResult);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(contentResult.Visibility))
            {
                return await contentFunction(contentResult);
            }

            return CannotReadResponse();
        }

        [NonAction]
        public async Task<IActionResult> UsingSpaceContentDtoAsync<TEntity, TDto>(string spaceHandle, string contentHandle, Func<TDto, SpaceSummaryDto, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where TEntity : Content where TDto : ContentDto, IProjectable<TEntity, TDto> => await UsingSpaceDtoAsync(spaceHandle, async (space) =>
        {
            var utcNow = DateTime.UtcNow;

            var contentsQueryable = context.Contents.OfType<TEntity>().AsQueryable();

            contentsQueryable = contentsQueryable.AsNoTracking();

            if (TryGetUserId(out Guid sourceUserId))
            {
                contentsQueryable = contentsQueryable.Include(content => content.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId));

                contentsQueryable = contentsQueryable.Where(content => content.Space!.UserRelationships.Any(userSpaceRelationship => userSpaceRelationship.SourceUserId == sourceUserId && userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned) || (content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow)));
            }
            else
            {
                contentsQueryable = contentsQueryable.Where(content => content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow));
            }

            if (Guid.TryParse(contentHandle, out Guid contentId))
            {
                contentsQueryable = contentsQueryable.Where(content => content.SpaceId == space.Id && content.Id == contentId);
            }
            else
            {
                var normalizedContentHandle = NormalizeHandle(contentHandle);

                contentsQueryable = contentsQueryable.Where(content => content.SpaceId == space.Id && content.Handle == normalizedContentHandle);
            }

            var contentResult = await contentsQueryable
                .Select(IsAuthenticated ? TDto.ProjectionWithRelationships : TDto.Projection)
                .FirstOrDefaultAsync();

            if (contentResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(contentResult.Visibility))
            {
                return await contentFunction(contentResult, space);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingSpaceContentAsync<T>(string spaceHandle, string contentHandle, Func<T, SpaceSummaryDto, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where T : Content => await UsingSpaceDtoAsync(spaceHandle, async (space) =>
        {
            T? contentResult;
            var utcNow = DateTime.UtcNow;

            var contentsQueryable = context.Contents.OfType<T>();

            if (settings?.AsNoTracking ?? true)
            {
                contentsQueryable = contentsQueryable.AsNoTracking();
            }

            if (TryGetUserId(out Guid sourceUserId))
            {
                contentsQueryable = contentsQueryable.Include(content => content.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId));

                contentsQueryable = contentsQueryable.Where(content => content.Space!.UserRelationships.Any(userSpaceRelationship => userSpaceRelationship.SourceUserId == sourceUserId && userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned) || (content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow)));
            }
            else
            {
                contentsQueryable = contentsQueryable.Where(content => content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow));
            }

            if (Guid.TryParse(contentHandle, out Guid contentId))
            {
                contentResult = await contentsQueryable.FirstOrDefaultAsync(content => content.SpaceId == space.Id && content.Id == contentId);
            }
            else
            {
                var normalizedContentHandle = NormalizeHandle(contentHandle);

                contentResult = await contentsQueryable.FirstOrDefaultAsync(content => content.SpaceId == space.Id && content.Handle == normalizedContentHandle);
            }

            if (contentResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(contentResult.Visibility))
            {
                return await contentFunction(contentResult, space);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingUserContentDtoAsync<TEntity, TDto>(string userHandle, string contentHandle, Func<TDto, UserSummaryDto, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where TEntity : Content where TDto : ContentDto, IProjectable<TEntity, TDto> => await UsingUserSummaryDtoAsync(userHandle, async (user) =>
        {
            var utcNow = DateTime.UtcNow;

            var contentsQueryable = context.Contents.OfType<TEntity>().AsQueryable();

            contentsQueryable = contentsQueryable.AsNoTracking();

            if (TryGetUserId(out Guid sourceUserId))
            {
                contentsQueryable = contentsQueryable.Include(content => content.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId));

                contentsQueryable = contentsQueryable.Where(content => content.UserId == sourceUserId || (content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow)));
            }
            else
            {
                contentsQueryable = contentsQueryable.Where(content => content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow));
            }

            if (Guid.TryParse(contentHandle, out Guid contentId))
            {
                contentsQueryable = contentsQueryable.Where(content => content.UserId == user.Id && content.Id == contentId);
            }
            else
            {
                var normalizedContentHandle = NormalizeHandle(contentHandle);

                contentsQueryable = contentsQueryable.Where(content => content.UserId == user.Id && content.Handle == normalizedContentHandle);
            }

            var contentResult = await contentsQueryable
                .Select(IsAuthenticated ? TDto.ProjectionWithRelationships : TDto.Projection)
                .FirstOrDefaultAsync();

            if (contentResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(contentResult.Visibility))
            {
                return await contentFunction(contentResult, user);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingUserContentAsync<T>(string userHandle, string contentHandle, Func<T, UserSummaryDto, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where T : Content => await UsingUserSummaryDtoAsync(userHandle, async (user) =>
        {
            T? contentResult;
            var utcNow = DateTime.UtcNow;

            var contentsQueryable = context.Contents.OfType<T>();

            if (settings != null)
            {
                if (settings.AsNoTracking)
                {
                    contentsQueryable = contentsQueryable.AsNoTracking();
                }

                if (settings.IncludeChildren)
                {
                    contentsQueryable = contentsQueryable.Include(content => content.Children);
                }
            }

            if (TryGetUserId(out Guid sourceUserId))
            {
                contentsQueryable = contentsQueryable.Include(content => content.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId));

                contentsQueryable = contentsQueryable.Where(content => content.UserId == sourceUserId || (content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow)));
            }
            else
            {
                contentsQueryable = contentsQueryable.Where(content => content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow));
            }

            if (Guid.TryParse(contentHandle, out Guid contentId))
            {
                contentResult = await contentsQueryable.FirstOrDefaultAsync(content => content.UserId == user.Id && content.Id == contentId);
            }
            else
            {
                var normalizedContentHandle = NormalizeHandle(contentHandle);

                contentResult = await contentsQueryable.FirstOrDefaultAsync(content => content.UserId == user.Id && content.Handle == normalizedContentHandle);
            }

            if (contentResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(contentResult.Visibility))
            {
                return await contentFunction(contentResult, user);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingUserEventOccurrenceDtoAsync(string userHandle, string eventHandle, string eventOccurrenceHandle, Func<EventOccurrenceDto, UserSummaryDto, Task<IActionResult>> eventOccurrenceFunction, ContextSettings? settings = null) => await UsingUserSummaryDtoAsync(userHandle, async (user) =>
        {
            var eventOccurrencesQueryable = context.EventOccurrences.AsQueryable();

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .AsNoTracking()
                .Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetUserId(out Guid sourceUserId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId));

                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published || eventOccurrence.UserId == sourceUserId);
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published);
            }

            if (!Guid.TryParse(eventHandle, out Guid eventId))
            {
                var normalizedEventHandle = NormalizeHandle(eventHandle);

                var @event = await context.Events.FirstOrDefaultAsync(@event => @event.UserId == user.Id && @event.Handle == normalizedEventHandle);

                if (@event == null)
                {
                    return NotFound();
                }

                eventId = @event.Id;
            }

            if (Guid.TryParse(eventOccurrenceHandle, out Guid eventOccurrenceId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.UserId == user.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Id == eventOccurrenceId);
            }
            else
            {
                var normalizedEventOccurrenceHandle = NormalizeHandle(eventOccurrenceHandle);

                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.UserId == user.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Handle == normalizedEventOccurrenceHandle);
            }

            var eventOccurrenceResult = await eventOccurrencesQueryable
                .Select(IsAuthenticated ? EventOccurrenceDto.ProjectionWithRelationships : EventOccurrenceDto.Projection)
                .FirstOrDefaultAsync();

            if (eventOccurrenceResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(eventOccurrenceResult.Visibility))
            {
                return await eventOccurrenceFunction(eventOccurrenceResult, user);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingUserEventOccurrenceAsync(string userHandle, string eventHandle, string eventOccurrenceHandle, Func<EventOccurrence, ApplicationUser, Task<IActionResult>> eventOccurrenceFunction, ContextSettings? settings = null) => await UsingUserAsync(userHandle, async (user) =>
        {
            EventOccurrence? eventOccurrenceResult;

            var eventOccurrencesQueryable = context.EventOccurrences.AsQueryable();

            if (settings?.AsNoTracking ?? true)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.AsNoTracking();
            }

            eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetUserId(out Guid sourceUserId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId));

                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published || eventOccurrence.UserId == sourceUserId);
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published);
            }

            if (!Guid.TryParse(eventHandle, out Guid eventId))
            {
                var normalizedEventHandle = NormalizeHandle(eventHandle);

                var @event = await context.Events.FirstOrDefaultAsync(@event => @event.UserId == user.Id && @event.Handle == normalizedEventHandle);

                if (@event == null)
                {
                    return NotFound();
                }

                eventId = @event.Id;
            }

            if (Guid.TryParse(eventOccurrenceHandle, out Guid eventOccurrenceId))
            {
                eventOccurrenceResult = await eventOccurrencesQueryable.FirstOrDefaultAsync(eventOccurrence => eventOccurrence.UserId == user.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Id == eventOccurrenceId);
            }
            else
            {
                var normalizedEventOccurrenceHandle = NormalizeHandle(eventOccurrenceHandle);

                eventOccurrenceResult = await eventOccurrencesQueryable.FirstOrDefaultAsync(eventOccurrence => eventOccurrence.UserId == user.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Handle == normalizedEventOccurrenceHandle);
            }

            if (eventOccurrenceResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(eventOccurrenceResult.Visibility))
            {
                return await eventOccurrenceFunction(eventOccurrenceResult, user);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingSpaceEventOccurrenceAsync(string spaceHandle, string eventHandle, string eventOccurrenceHandle, Func<EventOccurrence, Task<IActionResult>> eventOccurrenceFunction, ContextSettings? settings = null) => await UsingSpaceAsync(spaceHandle, async (space) =>
        {
            EventOccurrence? eventOccurrenceResult;

            var eventOccurrencesQueryable = context.EventOccurrences.AsQueryable();

            if (settings?.AsNoTracking ?? true)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.AsNoTracking();
            }

            eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetUserId(out Guid sourceUserId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId));
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published);
            }

            if (!Guid.TryParse(eventHandle, out Guid eventId))
            {
                var normalizedEventHandle = NormalizeHandle(eventHandle);

                var @event = await context.Events.FirstOrDefaultAsync(@event => @event.SpaceId == space.Id && @event.Handle == normalizedEventHandle);

                if (@event == null)
                {
                    return NotFound();
                }

                eventId = @event.Id;
            }

            if (Guid.TryParse(eventOccurrenceHandle, out Guid eventOccurrenceId))
            {
                eventOccurrenceResult = await eventOccurrencesQueryable.FirstOrDefaultAsync(eventOccurrence => eventOccurrence.SpaceId == space.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Id == eventOccurrenceId);
            }
            else
            {
                var normalizedEventOccurrenceHandle = NormalizeHandle(eventOccurrenceHandle);

                eventOccurrenceResult = await eventOccurrencesQueryable.FirstOrDefaultAsync(eventOccurrence => eventOccurrence.SpaceId == space.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Handle == normalizedEventOccurrenceHandle);
            }

            if (eventOccurrenceResult == null)
            {
                return NotFound();
            }

            if (await CanReadAsync(eventOccurrenceResult.Visibility))
            {
                return await eventOccurrenceFunction(eventOccurrenceResult);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public bool ImageValidationError(CreateImage createImage, out ActionResult? result)
        {
            if (createImage.File == null || createImage.File.Length == 0)
            {
                result = BadRequest();
                return true;
            }

            if (!Enum.TryParse(createImage.Type, out ImageType imageType))
            {
                result = ValidationProblem(statusCode: StatusCodes.Status422UnprocessableEntity);
                return true;
            }

            var extension = Path.GetExtension(createImage.File.FileName).ToLowerInvariant();

            if (extension != ".jpg" && extension != ".jpeg")
            {
                result = ValidationProblem(statusCode: StatusCodes.Status415UnsupportedMediaType);
                return true;
            }

            if (createImage.File.Length > 1024 * 1024)
            {
                result = ValidationProblem(statusCode: StatusCodes.Status413PayloadTooLarge);
                return true;
            }

            var (width, height) = imageType switch
            {
                ImageType.Banner => (1600, 900),
                ImageType.Card => (480, 360),
                ImageType.Icon => (400, 400),
                _ => throw new UnreachableException()
            };

            var dimensions = createImage.File.GetJpegDimensions();

            if (dimensions?.Width != width && dimensions?.Height != height)
            {
                result = ValidationProblem(statusCode: StatusCodes.Status422UnprocessableEntity);
                return true;
            }

            result = null;
            return false;
        }

        [NonAction]
        private async Task<bool> CanReadAsync(Visibility visibility)
        {
            var authorizationResult = await AuthorizationService.AuthorizeAsync(User, visibility, "CanRead");
            return authorizationResult.Succeeded;
        }

        [NonAction]
        private async Task<bool> CanWriteUserAsync(ApplicationUser user)
        {
            var authorizationResult = await AuthorizationService.AuthorizeAsync(User, user, "CanWriteUser");
            return authorizationResult.Succeeded;
        }

        [NonAction]
        private async Task<bool> CanWriteSpaceAsync(Space space)
        {
            var authorizationResult = await AuthorizationService.AuthorizeAsync(User, space, "CanWriteSpace");
            return authorizationResult.Succeeded;
        }

        [NonAction]
        public async Task<IActionResult> AddContentRelationship(Guid contentId, UserContentRelationshipLabel label)
        {
            if (TryGetUserId(out Guid sourceUserId))
            {
                var userContentRelationship = new ApplicationUserContentRelationship
                {
                    SourceUserId = sourceUserId,
                    TargetContentId = contentId,
                    Label = label,
                    CreatedAtUtc = DateTime.UtcNow
                };

                context.Add(userContentRelationship);

                try
                {
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException dbUpdateException) when (dbUpdateException.InnerException is PostgresException postgresException && postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                }

                return Created();
            }
            else
            {
                return Problem();
            }
        }

        [NonAction]
        public async Task<IActionResult> DeleteContentRelationship(Guid contentId, UserContentRelationshipLabel label)
        {
            if (TryGetUserId(out Guid sourceUserId))
            {
                var userContentRelationship = await context.UserContentRelationships.FirstOrDefaultAsync(userContentRelationship => userContentRelationship.TargetContentId == contentId && userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == label);

                if (userContentRelationship != null)
                {
                    context.Remove(userContentRelationship);
                    await context.SaveChangesAsync();
                }

                return NoContent();
            }
            else
            {
                return Problem();
            }
        }

        [NonAction]
        public async Task<IActionResult> AddSpaceRelationship(Guid spaceId, UserSpaceRelationshipLabel label)
        {
            if (TryGetUserId(out Guid sourceUserId))
            {
                var userSpaceRelationship = new ApplicationUserSpaceRelationship
                {
                    SourceUserId = sourceUserId,
                    TargetSpaceId = spaceId,
                    Label = label,
                    CreatedAtUtc = DateTime.UtcNow
                };

                context.Add(userSpaceRelationship);

                try
                {
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException dbUpdateException) when (dbUpdateException.InnerException is PostgresException postgresException && postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                }

                return Created();
            }
            else
            {
                return Problem();
            }
        }

        [NonAction]
        public async Task<IActionResult> DeleteSpaceRelationship(Guid spaceId, UserSpaceRelationshipLabel label)
        {
            if (TryGetUserId(out Guid sourceUserId))
            {
                var userSpaceRelationship = await context.UserSpaceRelationships.FirstOrDefaultAsync(userSpaceRelationship => userSpaceRelationship.TargetSpaceId == spaceId && userSpaceRelationship.SourceUserId == sourceUserId && userSpaceRelationship.Label == label);

                if (userSpaceRelationship != null)
                {
                    context.Remove(userSpaceRelationship);
                    await context.SaveChangesAsync();
                }

                return NoContent();
            }
            else
            {
                return Problem();
            }
        }

        [NonAction]
        public IQueryable<Note> ApplyNotesFilters(IQueryable<Note> notesQueryable, Guid? sourceUserId = null, NotesQuery? notesQuery = null, Guid? notesUserId = null, Guid? notesSpaceId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (sourceUserId.HasValue)
            {
                notesQueryable = notesQueryable
                    .Where(note => (note.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (notesQuery != null)
                {
                    notesQueryable = ApplyContentFilters(notesQueryable, sourceUserId.Value, notesQuery, notesUserId, notesSpaceId);
                }
            }
            else
            {
                notesQueryable = notesQueryable
                    .Where(note => note.Visibility == Visibility.Public)
                    .Where(note => note.Status == Status.Published)
                    .Where(note => note.PublishedAtUtc < utcNow);
            }

            return notesQueryable;
        }

        [NonAction]
        public IQueryable<Work> ApplyWorksFilters(IQueryable<Work> worksQueryable, Guid? sourceUserId = null, WorksQuery? worksQuery = null, Guid? worksUserId = null, Guid? worksSpaceId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (sourceUserId.HasValue)
            {
                worksQueryable = worksQueryable
                    .Where(work => (work.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (worksQuery != null)
                {
                    worksQueryable = ApplyContentFilters(worksQueryable, sourceUserId.Value, worksQuery, worksUserId, worksSpaceId);
                }
            }
            else
            {
                worksQueryable = worksQueryable
                    .Where(work => work.Visibility == Visibility.Public)
                    .Where(work => work.Status == Status.Published)
                    .Where(work => !work.PublishedAtUtc.HasValue || work.PublishedAtUtc.Value < utcNow);
            }

            return worksQueryable;
        }

        [NonAction]
        public IQueryable<EventOccurrence> ApplyEventOccurrencesFilters(IQueryable<EventOccurrence> eventOccurrencesQueryable, Guid? sourceUserId = null, EventOccurrencesQuery? eventOccurrencesQuery = null, Guid? eventOccurrencesUserId = null, Guid? eventOccurrencesSpaceId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (sourceUserId.HasValue)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => (eventOccurrence.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (eventOccurrencesQuery != null)
                {
                    eventOccurrencesQueryable = ApplyContentFilters(eventOccurrencesQueryable, sourceUserId.Value, eventOccurrencesQuery, eventOccurrencesUserId, eventOccurrencesSpaceId);
                }
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => eventOccurrence.Visibility == Visibility.Public)
                    .Where(eventOccurrence => eventOccurrence.Status == Status.Published)
                    .Where(eventOccurrence => !eventOccurrence.PublishedAtUtc.HasValue || eventOccurrence.PublishedAtUtc.Value < utcNow);
            }

            return eventOccurrencesQueryable;
        }

        private static IQueryable<T> ApplyContentFilters<T>(IQueryable<T> contentsQueryable, Guid sourceUserId, ContentsQuery contentsQuery, Guid? contentsUserId = null, Guid? contentsSpaceId = null) where T : Content
        {
            if (contentsUserId.HasValue)
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserId == contentsUserId.Value);
            }
            else if (contentsSpaceId.HasValue)
            {
                contentsQueryable = contentsQueryable.Where(workd => workd.SpaceId == contentsSpaceId.Value);
            }

            if (contentsQuery.Bookmarked == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsBookmarked));
            }
            else if (contentsQuery.Bookmarked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsBookmarked));
            }

            if (contentsQuery.Liked == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsLiked));
            }
            else if (contentsQuery.Liked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsLiked));
            }

            if (contentsQuery.Hidden == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsHidden));
            }
            else if (contentsQuery.Hidden != "show")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsHidden));
            }

            if (contentsQuery.Collected == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsCollected));
            }
            else if (contentsQuery.Collected == "hide")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsCollected));
            }

            if (contentsQuery.Followed == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.User != null && work.User.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId && userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed));
            }
            else if (contentsQuery.Followed == "hide")
            {
                contentsQueryable = contentsQueryable.Where(work => work.User != null && !work.User.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId && userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed));
            }

            return contentsQueryable;
        }
    }

    public class ContextSettings
    {
        public bool AccessRequired { get; set; } = false;
        public bool AsNoTracking { get; set; } = true;
        public bool IncludeImages { get; set; } = false;
        public bool IncludeRelationships { get; set; } = true;
        public bool IncludeChildren { get; set; } = false;
    }
}
