using System.Net.Mime;
using Anatini.Server.Common;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Entities.Extensions;
using Anatini.Server.Dtos.Spaces;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Anatini.Server.Spaces
{
    [ApiController]
    [Route("api/spaces")]
    public class SpacesController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpPost]
        [Authorize(Policy = "IsTrusted")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostSpace([FromForm] CreateSpace createSpace) => await UsingAccountDtoAsync(async (user) =>
        {
            var space = Context.AddSpace(user.Id, createSpace.Name, createSpace.Visibility, NormalizeHandleOrNull(createSpace.Handle));

            await Context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSpace), new { spaceHandle = space.Handle }, await SpaceDto.FromEntity(space).ToSpaceResultAsync(BlobService));
        });


        [HttpGet("{spaceHandle}")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSpace(string spaceHandle) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            return Ok(await space.ToSpaceResultAsync(BlobService));
        });

        [Authorize]
        [HttpGet("{spaceHandle}/edit")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSpaceEdit(string spaceHandle) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            return Ok(await space.ToSpaceResultAsync(BlobService));
        }, new ContextSettings { AccessRequired = true });

        [Authorize]
        [HttpPatch("{spaceHandle}")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchSpace(string spaceHandle, [FromForm] UpdateSpace updateSpace) => await UsingProfileAsync<Space>(spaceHandle, async (space) =>
        {
            return NoContent();
        });

        [Authorize]
        [HttpPost("{spaceHandle}/images")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostImage(string spaceHandle, [FromForm] CreateImage createImage) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            if (ImageValidationError(createImage, out ActionResult? issue))
            {
                return issue ?? BadRequest();
            }

            var normalizedHandle = NormalizeHandle(createImage.Handle);

            var blobContainerName = "anatini-dev";
            var blobName = $"{space.Id}/{normalizedHandle}{Path.GetExtension(createImage.File.FileName)}";

            await BlobService.UploadAsync(createImage.File, blobContainerName, blobName);

            Context.AddProfileImage(space.Id, normalizedHandle, blobContainerName, blobName, createImage.AltText);
            await Context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetImage), new { spaceId = space.Id, imageId = normalizedHandle }, new { SpaceId = space.Id, ImageId = normalizedHandle });
        }, new ContextSettings { AccessRequired = true });

        [Authorize]
        [HttpGet("{spaceHandle}/images/{imageHandle}")]
        public async Task<IActionResult> GetImage(string spaceHandle, string imageHandle) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            return Ok($"TODO Image Result for {imageHandle}");
        });

        [Authorize]
        [HttpPost("{spaceHandle}/follow")]
        public async Task<IActionResult> PostSpaceFollow(string spaceHandle) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            return await AddProfileRelationship(space.Id, AccountProfileRelationshipLabel.IsFollowed);
        });

        [Authorize]
        [HttpDelete("{spaceHandle}/follow")]
        public async Task<IActionResult> DeleteSpaceFollow(string spaceHandle) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            return await DeleteProfileRelationship(space.Id, AccountProfileRelationshipLabel.IsFollowed);
        });

        [Authorize]
        [HttpPost("{spaceHandle}/hide")]
        public async Task<IActionResult> PostSpaceHide(string spaceHandle) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            return await AddProfileRelationship(space.Id, AccountProfileRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{spaceHandle}/hide")]
        public async Task<IActionResult> DeleteSpaceHide(string spaceHandle) => await UsingProfileDtoAsync<Space, SpaceDto>(spaceHandle, async (space) =>
        {
            return await DeleteProfileRelationship(space.Id, AccountProfileRelationshipLabel.IsHidden);
        });
    }
}
