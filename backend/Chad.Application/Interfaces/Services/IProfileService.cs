using Chad.Application.DTOs.Profile;
using Chad.Domain.Entities;

namespace Chad.Application.Interfaces.Services;

public interface IProfileService: IScopedService
{
    public Task<Profile?> GetCurrentProfile(Guid id);

    // Paged in 10
    public Task<IList<Profile>> GetProfiles(int page, int take = 10);

    public Task<Profile> CreateProfile(CreateProfileDto profile);

    public Task<Profile> UpdateProfile(Guid profileId, UpdateProfileDto profile);

    public Task<bool> DeleteProfile(Guid profileId);
}
