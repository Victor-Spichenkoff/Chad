using Chad.Application.DTOs.Model;
using Chad.Domain.Entities;

namespace Chad.Application.Interfaces.Services;

public interface IModelService: IScopedService
{
    public Task<ModelResponseWithApiKey> GetModel(Guid modelId);


    // Paged in 10
    public Task<IList<ModelResponse>> GetModels(int page, int take = 10, Guid? profileId = null);

    public Task<ModelResponse> CreateModel(CreateModelDto model);

    public Task<ModelResponse> UpdateModel(Guid modelId, UpdateModelDto model);
    public Task<ModelResponse> UpdatePriority(Guid modelId, int newPriority);

    public Task<bool> DeleteModel(Guid modelId);
}
