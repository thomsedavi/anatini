using System.Diagnostics;
using System.Security.Claims;
using Anatini.Server.Common;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Content;
using Anatini.Server.Dtos.Events;
using Anatini.Server.Dtos.Notes;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Dtos.Spaces;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Dtos.Works;
using Anatini.Server.Enums;
using Anatini.Server.Expressions;
using Anatini.Server.Images.Services;
using Anatini.Server.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using Npgsql;

namespace Anatini.Server
{
    public class AnatiniControllerBase(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : ControllerBase
    {
        public const string ActiveProfileHeaderKey = "X-Active-Profile-Id";

        public ClaimsPrincipal ClaimsPrincipal => User;
        public bool IsAuthenticated => ClaimsPrincipal.Identity?.IsAuthenticated ?? false;
        private IActionResult CannotReadResponse() => IsAuthenticated ? Forbid() : Unauthorized();

        public ApplicationDbContext Context => context;
        public UserManager<Account> AccountManager => accountManager;
        public IBlobService BlobService => blobService;
        private IAuthorizationService AuthorizationService => HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();

        [NonAction]
        public bool TryGetRequesterAccountId(out Guid requesterAccountIdResult) => Guid.TryParse(ClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier), out requesterAccountIdResult);

        [NonAction]
        public bool TryGetRequesterProfileId(out Guid requesterProfileIdResult)
        {
            return TryGetRequesterIds(out Guid _, out requesterProfileIdResult);
        }

        [NonAction]
        public bool TryGetRequesterIds(out Guid requesterAccountIdResult, out Guid requesterProfileIdResult)
        {
            requesterAccountIdResult = default;
            requesterProfileIdResult = default;

            if (!TryGetRequesterAccountId(out Guid requesterAccountId))
            {
                return false;
            }

            if (Request.Headers.TryGetValue(ActiveProfileHeaderKey, out StringValues value) && Guid.TryParse(value.FirstOrDefault(), out Guid requesterProfileId) && context.AccountProfileRelationships.Any(a => a.SourceAccountId == requesterAccountId && a.TargetProfileId == requesterProfileId && a.Label == AccountProfileRelationshipLabel.IsOwned))
            {
                requesterAccountIdResult = requesterAccountId;
                requesterProfileIdResult = requesterProfileId;
                return true;
            }

            var requesterProfile = context.UserProfiles.FirstOrDefault(user => user.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned));

            if (requesterProfile != null)
            {
                requesterAccountIdResult = requesterAccountId;
                requesterProfileIdResult = requesterProfile.Id;
                return true;
            }

            return false;
        }

        [NonAction]
        public string NormalizeHandle(string handle) => handle.ToLower();
        [NonAction]
        public string? NormalizeHandleOrNull(string? handle) => handle != null ? NormalizeHandle(handle) : null;
        [NonAction]
        public string NormalizeName(string name) => accountManager.NormalizeName(name);
        [NonAction]
        public string NormalizeEmail(string email) => accountManager.NormalizeEmail(email);

        [NonAction]
        public async Task<IActionResult> UsingAccountDtoAsync(Guid accountId, Func<AccountDto, Task<IActionResult>> accountFunction)
        {
            var accountsQueryable = context.Accounts;

            accountsQueryable = accountsQueryable.AsNoTracking();

            accountsQueryable = accountsQueryable
                .Include(account => account.GivenProfileRelationships.Where(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned))
                    .ThenInclude(accountProfileRelationship => accountProfileRelationship.TargetProfile);

            var account = await accountsQueryable
                .Select(TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId) ? AccountDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId) : AccountDto.Projection)
                .FirstOrDefaultAsync(account => account.Id == accountId);

            if (account == null)
            {
                return NotFound();
            }

            return await accountFunction(account);
        }

        [NonAction]
        public async Task<IActionResult> UsingAccountDtoAsync(Func<AccountDto, Task<IActionResult>> accountFunction)
        {
            var accountsQueryable = context.Accounts;

            accountsQueryable = accountsQueryable.AsNoTracking();

            accountsQueryable = accountsQueryable
                .Include(account => account.GivenProfileRelationships.Where(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned))
                    .ThenInclude(accountProfileRelationship => accountProfileRelationship.TargetProfile);

            if (TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                var account = await accountsQueryable
                    .Select(AccountDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId))
                    .FirstOrDefaultAsync(account => account.Id == requesterAccountId);

                if (account == null)
                {
                    return Problem();
                }

                return await accountFunction(account);
            }

            return Unauthorized();
        }

        [NonAction]
        public async Task<IActionResult> UsingProfileSummaryDtoAsync<TProfile>(string profileHandle, Func<ProfileSummaryDto, Task<IActionResult>> profileFunction, ContextSettings? settings = null) where TProfile : Profile
        {
            var profilesQueryable = context.Profiles.OfType<TProfile>();

            profilesQueryable = profilesQueryable.AsNoTracking();

            var selector = ProfileSummaryDto.Projection;

            if (settings != null)
            {
                if (settings.IncludeImages)
                {
                    profilesQueryable = profilesQueryable.Include(profile => profile.Images);
                }

                if (settings.IncludeRelationships && TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
                {
                    selector = ProfileSummaryDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId);

                }
            }

            if (Guid.TryParse(profileHandle, out Guid profileId))
            {
                profilesQueryable = profilesQueryable.Where(profile => profile.Id == profileId);
            }
            else
            {
                var normalizedProfileHandle = NormalizeHandle(profileHandle);

                profilesQueryable = profilesQueryable.Where(profile => profile.Handle == normalizedProfileHandle || profile.Handles.Any(handle => handle.Handle == normalizedProfileHandle));
            }

            var profileResult = await profilesQueryable
                .Select(selector)
                .FirstOrDefaultAsync();

            if (profileResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profileResult.Id))
                {
                    return await profileFunction(profileResult);
                }

                return CannotReadResponse();
            }


            if (await CanReadAsync(profileResult.Visibility))
            {
                return await profileFunction(profileResult);
            }

            return CannotReadResponse();
        }

        [NonAction]
        public async Task<IActionResult> UsingProfileAsync<TProfile>(string profileHandle, Func<TProfile, Task<IActionResult>> profileFunction, ContextSettings? settings = null) where TProfile : Profile
        {
            TProfile? profileResult;

            var profilesQueryable = context.Profiles.OfType<TProfile>();

            if (settings != null)
            {
                if (settings.AsNoTracking)
                {
                    profilesQueryable = profilesQueryable.AsNoTracking();
                }

                if (settings.IncludeSettings)
                {
                    profilesQueryable = profilesQueryable.Include(profile => profile.Settings);
                }

                if (settings.IncludeImages)
                {
                    profilesQueryable = profilesQueryable.Include(profile => profile.Images);
                }

                if (settings.IncludeRelationships && TryGetRequesterAccountId(out Guid requesterAccountId))
                {
                    profilesQueryable = profilesQueryable.Include(profile => profile.ReceivedAccountRelationships.Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId));
                }
            }

            if (Guid.TryParse(profileHandle, out Guid profileId))
            {
                profileResult = await profilesQueryable.FirstOrDefaultAsync(profile => profile.Id == profileId);
            }
            else
            {
                var normalizedProfileHandle = NormalizeHandle(profileHandle);

                profileResult = await profilesQueryable.FirstOrDefaultAsync(profile => profile.Handle == normalizedProfileHandle || profile.Handles.Any(handle => handle.Handle == normalizedProfileHandle));
            }

            if (profileResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profileResult.Id))
                {
                    return await profileFunction(profileResult);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(profileResult.Visibility))
            {
                return await profileFunction(profileResult);
            }

            return CannotReadResponse();
        }

        private async Task<IActionResult> UsingProfileDtoAsync<TProfile, TProfileDto>(string profileHandle, Func<TProfileDto, Task<IActionResult>> profileFunction, ContextSettings? settings = null) where TProfile : Profile where TProfileDto : ProfileDto, IProjectable<TProfile, TProfileDto>
        {
            var profilesQueryable = context.Profiles.OfType<TProfile>();

            profilesQueryable = profilesQueryable
                .AsNoTracking()
                .Include(profile => profile.Settings);

            var selector = TProfileDto.Projection;

            if (settings != null)
            {
                if (settings.IncludeImages)
                {
                    profilesQueryable = profilesQueryable.Include(profile => profile.Images);
                }

                if (settings.IncludeRelationships && TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
                {
                    selector = TProfileDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId);
                }
            }

            if (Guid.TryParse(profileHandle, out Guid profileId))
            {
                profilesQueryable = profilesQueryable.Where(profile => profile.Id == profileId);
            }
            else
            {
                var normalizedProfileHandle = NormalizeHandle(profileHandle);

                profilesQueryable = profilesQueryable.Where(profile => profile.Handle == normalizedProfileHandle || profile.Handles.Any(handle => handle.Handle == normalizedProfileHandle));
            }

            var profileResult = await profilesQueryable
                .Select(selector)
                .FirstOrDefaultAsync();

            if (profileResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profileResult.Id))
                {
                    return await profileFunction(profileResult);
                }

                return CannotReadResponse();
            }


            if (await CanReadAsync(profileResult.Visibility))
            {
                return await profileFunction(profileResult);
            }

            return CannotReadResponse();
        }

        private async Task<IActionResult> UsingContentDtoAsync<TContent, TContentDto>(Guid contentId, Func<TContentDto, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where TContent : Content where TContentDto : ContentDto, IProjectable<TContent, TContentDto>
        {
            TContentDto? contentResult;

            var contentsQueryable = context.Contents.OfType<TContent>();

            var selector = TContentDto.Projection;

            if (settings != null)
            {
                if (settings.AsNoTracking)
                {
                    contentsQueryable = contentsQueryable.AsNoTracking();
                }

                if (settings.IncludeRelationships && TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
                {
                    selector = TContentDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId);
                }
            }

            contentsQueryable = contentsQueryable.Include(content => content.Profile);

            contentResult = await contentsQueryable
                .Select(selector)
                .FirstOrDefaultAsync(content => content.Id == contentId);

            if (contentResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(contentResult.ProfileId))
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

        private async Task<IActionResult> UsingProfileContentDtoAsync<TProfile, TContent, TContentDto>(string profileHandle, string contentHandle, Func<TContentDto, ProfileSummaryDto, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where TProfile : Profile where TContent : Content where TContentDto : ContentDto, IProjectable<TContent, TContentDto> => await UsingProfileSummaryDtoAsync<TProfile>(profileHandle, async (profileSummary) =>
        {
            var utcNow = DateTime.UtcNow;

            var contentsQueryable = context.Contents.OfType<TContent>().AsQueryable();

            contentsQueryable = contentsQueryable.AsNoTracking();

            var selector = TContentDto.Projection;

            if (TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned) || (content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow)));

                selector = TContentDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId);
            }
            else
            {
                contentsQueryable = contentsQueryable.Where(content => content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow));
            }

            if (Guid.TryParse(contentHandle, out Guid contentId))
            {
                contentsQueryable = contentsQueryable.Where(content => content.ProfileId == profileSummary.Id && content.Id == contentId);
            }
            else
            {
                var normalizedContentHandle = NormalizeHandle(contentHandle);

                contentsQueryable = contentsQueryable.Where(content => content.ProfileId == profileSummary.Id && content.Handle == normalizedContentHandle);
            }

            var contentResult = await contentsQueryable
                .Select(selector)
                .FirstOrDefaultAsync();

            if (contentResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profileSummary.Id))
                {
                    return await contentFunction(contentResult, profileSummary);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(contentResult.Visibility))
            {
                return await contentFunction(contentResult, profileSummary);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingProfileContentAsync<TProfile, TContent>(string profileHandle, string contentHandle, Func<TContent, ProfileSummaryDto, Task<IActionResult>> contentFunction, ContextSettings? settings = null) where TProfile : Profile where TContent : Content => await UsingProfileSummaryDtoAsync<TProfile>(profileHandle, async (profileSummary) =>
        {
            TContent? contentResult;
            var utcNow = DateTime.UtcNow;

            var contentsQueryable = context.Contents.OfType<TContent>();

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

            if (TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                contentsQueryable = contentsQueryable.Include(content => content.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId));

                contentsQueryable = contentsQueryable.Where(content => content.Profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned) || (content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow)));
            }
            else
            {
                contentsQueryable = contentsQueryable.Where(content => content.Status == Status.Published && (!content.PublishedAtUtc.HasValue || content.PublishedAtUtc.Value < utcNow));
            }

            if (Guid.TryParse(contentHandle, out Guid contentId))
            {
                contentResult = await contentsQueryable.FirstOrDefaultAsync(content => content.ProfileId == profileSummary.Id && content.Id == contentId);
            }
            else
            {
                var normalizedContentHandle = NormalizeHandle(contentHandle);

                contentResult = await contentsQueryable.FirstOrDefaultAsync(content => content.ProfileId == profileSummary.Id && content.Handle == normalizedContentHandle);
            }

            if (contentResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profileSummary.Id))
                {
                    return await contentFunction(contentResult, profileSummary);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(contentResult.Visibility))
            {
                return await contentFunction(contentResult, profileSummary);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingProfileEventOccurrenceDtoAsync<TProfile>(string profileHandle, string eventHandle, string eventOccurrenceHandle, Func<EventOccurrenceDto, ProfileSummaryDto, Task<IActionResult>> eventOccurrenceFunction, ContextSettings? settings = null) where TProfile : Profile => await UsingProfileSummaryDtoAsync<TProfile>(profileHandle, async (profileSummary) =>
        {
            var eventOccurrencesQueryable = context.EventOccurrences.AsQueryable();

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .AsNoTracking()
                .Include(eventOccurrence => eventOccurrence.Parent);

            var selector = EventOccurrenceDto.Projection;

            if (TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => eventOccurrence.Status == Status.Published || eventOccurrence.Profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned));

                selector = EventOccurrenceDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId);
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => eventOccurrence.Status == Status.Published);
            }

            if (!Guid.TryParse(eventHandle, out Guid eventId))
            {
                var normalizedEventHandle = NormalizeHandle(eventHandle);

                var @event = await context.Events.FirstOrDefaultAsync(@event => @event.ProfileId == profileSummary.Id && @event.Handle == normalizedEventHandle);

                if (@event == null)
                {
                    return NotFound();
                }

                eventId = @event.Id;
            }

            if (Guid.TryParse(eventOccurrenceHandle, out Guid eventOccurrenceId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.ProfileId == profileSummary.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Id == eventOccurrenceId);
            }
            else
            {
                var normalizedEventOccurrenceHandle = NormalizeHandle(eventOccurrenceHandle);

                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.ProfileId == profileSummary.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Handle == normalizedEventOccurrenceHandle);
            }

            var eventOccurrenceResult = await eventOccurrencesQueryable
                .Select(selector)
                .FirstOrDefaultAsync();

            if (eventOccurrenceResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profileSummary.Id))
                {
                    return await eventOccurrenceFunction(eventOccurrenceResult, profileSummary);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(eventOccurrenceResult.Visibility))
            {
                return await eventOccurrenceFunction(eventOccurrenceResult, profileSummary);
            }

            return CannotReadResponse();
        }, settings);

        private async Task<IActionResult> UsingProfileEventOccurrenceAsync<TProfile, TProfileDto>(string profileHandle, string eventHandle, string eventOccurrenceHandle, Func<EventOccurrence, TProfileDto, Task<IActionResult>> eventOccurrenceFunction, ContextSettings? settings = null) where TProfile : Profile where TProfileDto : ProfileDto, IProjectable<TProfile, TProfileDto> => await UsingProfileDtoAsync<TProfile, TProfileDto>(profileHandle, async (profile) =>
        {
            EventOccurrence? eventOccurrenceResult;

            var eventOccurrencesQueryable = context.EventOccurrences.AsQueryable();

            if (settings?.AsNoTracking ?? true)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.AsNoTracking();
            }

            eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId));

                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published || eventOccurrence.Profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned));
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published);
            }

            if (!Guid.TryParse(eventHandle, out Guid eventId))
            {
                var normalizedEventHandle = NormalizeHandle(eventHandle);

                var @event = await context.Events.FirstOrDefaultAsync(@event => @event.ProfileId == profile.Id && @event.Handle == normalizedEventHandle);

                if (@event == null)
                {
                    return NotFound();
                }

                eventId = @event.Id;
            }

            if (Guid.TryParse(eventOccurrenceHandle, out Guid eventOccurrenceId))
            {
                eventOccurrenceResult = await eventOccurrencesQueryable.FirstOrDefaultAsync(eventOccurrence => eventOccurrence.ProfileId == profile.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Id == eventOccurrenceId);
            }
            else
            {
                var normalizedEventOccurrenceHandle = NormalizeHandle(eventOccurrenceHandle);

                eventOccurrenceResult = await eventOccurrencesQueryable.FirstOrDefaultAsync(eventOccurrence => eventOccurrence.ProfileId == profile.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Handle == normalizedEventOccurrenceHandle);
            }

            if (eventOccurrenceResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profile.Id))
                {
                    return await eventOccurrenceFunction(eventOccurrenceResult, profile);
                }

                return CannotReadResponse();
            }

            if (await CanReadAsync(eventOccurrenceResult.Visibility))
            {
                return await eventOccurrenceFunction(eventOccurrenceResult, profile);
            }

            return CannotReadResponse();
        }, settings);

        [NonAction]
        public async Task<IActionResult> UsingProfileEventOccurrenceAsync<TProfile>(string profileHandle, string eventHandle, string eventOccurrenceHandle, Func<EventOccurrence, Task<IActionResult>> eventOccurrenceFunction, ContextSettings? settings = null) where TProfile : Profile => await UsingProfileAsync<TProfile>(profileHandle, async (profile) =>
        {
            EventOccurrence? eventOccurrenceResult;

            var eventOccurrencesQueryable = context.EventOccurrences.AsQueryable();

            if (settings?.AsNoTracking ?? true)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.AsNoTracking();
            }

            eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Include(eventOccurrence => eventOccurrence.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId));

                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published || eventOccurrence.Profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned));
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Status == Status.Published);
            }

            if (!Guid.TryParse(eventHandle, out Guid eventId))
            {
                var normalizedEventHandle = NormalizeHandle(eventHandle);

                var @event = await context.Events.FirstOrDefaultAsync(@event => @event.ProfileId == profile.Id && @event.Handle == normalizedEventHandle);

                if (@event == null)
                {
                    return NotFound();
                }

                eventId = @event.Id;
            }

            if (Guid.TryParse(eventOccurrenceHandle, out Guid eventOccurrenceId))
            {
                eventOccurrenceResult = await eventOccurrencesQueryable
                    .FirstOrDefaultAsync(eventOccurrence => eventOccurrence.ProfileId == profile.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Id == eventOccurrenceId);
            }
            else
            {
                var normalizedEventOccurrenceHandle = NormalizeHandle(eventOccurrenceHandle);

                eventOccurrenceResult = await eventOccurrencesQueryable
                    .FirstOrDefaultAsync(eventOccurrence => eventOccurrence.ProfileId == profile.Id && eventOccurrence.ParentId == eventId && eventOccurrence.Handle == normalizedEventOccurrenceHandle);
            }

            if (eventOccurrenceResult == null)
            {
                return NotFound();
            }

            if (settings?.AccessRequired ?? false)
            {
                if (await CanWriteProfileAsync(profile.Id))
                {
                    return await eventOccurrenceFunction(eventOccurrenceResult);
                }

                return CannotReadResponse();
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
            var authorizationResult = await AuthorizationService.AuthorizeAsync(ClaimsPrincipal, visibility, "CanRead");
            return authorizationResult.Succeeded;
        }

        [NonAction]
        private async Task<bool> CanWriteProfileAsync(Guid profileId)
        {
            var authorizationResult = await AuthorizationService.AuthorizeAsync(ClaimsPrincipal, profileId, "CanWriteProfile");
            return authorizationResult.Succeeded;
        }

        [NonAction]
        public async Task<IActionResult> AddContentRelationship(Guid contentId, ProfileContentRelationshipLabel label)
        {
            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                var profileContentRelationship = new ProfileContentRelationship
                {
                    SourceProfileId = requesterProfileId,
                    TargetContentId = contentId,
                    Label = label,
                    CreatedAtUtc = DateTime.UtcNow
                };

                context.Add(profileContentRelationship);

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
        public async Task<IActionResult> DeleteContentRelationship(Guid contentId, ProfileContentRelationshipLabel label)
        {
            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                var profileContentRelationship = await context.ProfileContentRelationships.FirstOrDefaultAsync(profileContentRelationship => profileContentRelationship.TargetContentId == contentId && profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == label);

                if (profileContentRelationship != null)
                {
                    context.Remove(profileContentRelationship);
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
        public async Task<IActionResult> AddProfileRelationship(Guid profileId, ProfileProfileRelationshipLabel label)
        {
            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                var profileProfileRelationship = new ProfileProfileRelationship
                {
                    SourceProfileId = requesterProfileId,
                    TargetProfileId = profileId,
                    Label = label,
                    CreatedAtUtc = DateTime.UtcNow
                };

                context.Add(profileProfileRelationship);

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
        public async Task<IActionResult> DeleteProfileRelationship(Guid profileId, ProfileProfileRelationshipLabel label)
        {
            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                var profileProfileRelationship = await context.ProfileProfileRelationships.FirstOrDefaultAsync(profileProfileRelationship => profileProfileRelationship.TargetProfileId == profileId && profileProfileRelationship.SourceProfileId == requesterProfileId && profileProfileRelationship.Label == label);

                if (profileProfileRelationship != null)
                {
                    context.Remove(profileProfileRelationship);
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
        public async Task<IActionResult> UsingUserDtoAsync(string userHandle, Func<UserDto, Task<IActionResult>> userFunction, ContextSettings? settings = null) => await UsingProfileDtoAsync<User, UserDto>(userHandle, userFunction, settings);

        [NonAction]
        public async Task<IActionResult> UsingSpaceDtoAsync(string spaceHandle, Func<SpaceDto, Task<IActionResult>> spaceFunction, ContextSettings? settings = null) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, spaceFunction, settings);

        [NonAction]
        public async Task<IActionResult> UsingProfileNoteDtoAsync<TProfile>(string profileHandle, string noteHandle, Func<NoteDto, ProfileSummaryDto, Task<IActionResult>> noteFunction, ContextSettings? settings = null) where TProfile : Profile => await UsingProfileContentDtoAsync<TProfile, Note, NoteDto>(profileHandle, noteHandle, noteFunction, settings);

        [NonAction]
        public async Task<IActionResult> UsingProfileWorkDtoAsync<TProfile>(string profileHandle, string workHandle, Func<WorkDto, ProfileSummaryDto, Task<IActionResult>> workFunction, ContextSettings? settings = null) where TProfile : Profile => await UsingProfileContentDtoAsync<TProfile, Work, WorkDto>(profileHandle, workHandle, workFunction, settings);

        [NonAction]
        public async Task<IActionResult> UsingProfileEventDtoAsync<TProfile>(string profileHandle, string eventHandle, Func<EventDto, ProfileSummaryDto, Task<IActionResult>> eventFunction, ContextSettings? settings = null) where TProfile : Profile => await UsingProfileContentDtoAsync<TProfile, Event, EventDto>(profileHandle, eventHandle, eventFunction, settings);

        [NonAction]
        public async Task<IActionResult> UsingWorkDtoAsync(Guid workId, Func<WorkDto, Task<IActionResult>> workFunction, ContextSettings? settings = null) => await UsingContentDtoAsync<Work, WorkDto>(workId, workFunction, settings);
    }

    public class ContextSettings
    {
        public bool AccessRequired { get; set; } = false;
        public bool AsNoTracking { get; set; } = true;
        public bool IncludeSettings { get; set; } = false;
        public bool IncludeImages { get; set; } = false;
        public bool IncludeRelationships { get; set; } = true;
        public bool IncludeChildren { get; set; } = false;
    }
}
