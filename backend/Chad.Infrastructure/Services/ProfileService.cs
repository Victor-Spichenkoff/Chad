using Chad.Application.DTOs.Profile;
using Chad.Application.Interfaces.Services;
using Chad.Domain.Entities;
using Chad.Domain.Exceptions;
using Chad.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly ChadDbContext _context;

    public ProfileService(ChadDbContext context)
    {
        _context = context;
    }

    public async Task<Profile?> GetCurrentProfile(Guid id)
    {
        return await _context.Profiles.GetByIdAsync(id);
    }

    public async Task<IList<Profile>> GetProfiles(int page, int take = 10)
    {
        return await _context.Profiles
            .Skip(page * take)
            .Take(take)
            .ToListAsync();
    }

    public async Task<Profile> CreateProfile(CreateProfileDto profile)
    {
        var createdProfile = new Profile(profile.Name);

        var created = await _context.CreateAsync(createdProfile);
        return created;
    }

    public async Task<Profile> UpdateProfile(Guid profileId, UpdateProfileDto profile)
    {
        var foundProfile =  await _context.Profiles.GetByIdAsync(profileId);
        if (foundProfile == null)
            throw new NotFoundException("Profile not found");
        foundProfile.Update(profile.Name);

        return await _context.UpdateAsync(foundProfile);
    }

    public async Task<bool> DeleteProfile(Guid profileId)
    {
        var profile = await _context.Profiles.GetByIdAsync(profileId);

        if(profile == null)
            throw new NotFoundException("Profile not found");

        return await _context.SoftDeleteAsync(profile);
    }
}
