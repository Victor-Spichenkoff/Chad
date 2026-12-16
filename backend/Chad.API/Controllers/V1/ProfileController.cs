using Asp.Versioning;
using Chad.Application.DTOs.Profile;
using Chad.Application.Interfaces.Services;
using Chad.Domain.Entities;
using Chad.Domain.Exceptions;
using Chad.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("[controller]")]
public class ProfileController : ChadController
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet()]
    [ProducesResponseType(typeof(IList<Profile>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] int page = 0, [FromQuery] int take = 10)
    {
        return Ok(await _profileService.GetProfiles(page, take));
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(Profile), StatusCodes.Status200OK)]
    [ProducesResponseType( StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMe()
    {
        if (ProfileId == null)
            throw new UnauthorizedException("Log in to use it");

        var profile = await _profileService.GetCurrentProfile((Guid)ProfileId);

        if(profile == null)
            return NotFound();
        return Ok(profile);
    }


    [HttpPost("")]
    [ProducesResponseType(typeof(Profile), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateProfileDto profile)
    {
        return Ok(await _profileService.CreateProfile(profile));
    }



    [HttpPut("{profileId}")]
    [ProducesResponseType(typeof(Profile), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update (Guid profileId, [FromBody] UpdateProfileDto profile)
    {
        return Ok(await _profileService.UpdateProfile(profileId,  profile));
    }

    [HttpDelete("{profileId}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid profileId)
    {
        return Ok(await _profileService.DeleteProfile(profileId));
    }
}
