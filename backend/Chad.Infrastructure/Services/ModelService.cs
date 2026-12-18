using Chad.Application.DTOs.Model;
using Chad.Application.Interfaces;
using Chad.Application.Interfaces.Services;
using Chad.Application.Utils.Format;
using Chad.Domain.Entities;
using Chad.Domain.Exceptions;
using Chad.Infrastructure.Extensions;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure.Services;

public class ModelService : IModelService
{
    private readonly ChadDbContext _context;
    private readonly ISecretProtector _protector;

    public ModelService(ChadDbContext context, ISecretProtector protect)
    {
        _context = context;
        this._protector = protect;
    }

    public async Task<ModelResponseWithApiKey> GetModel(Guid modelId)
    {
        var model = await _context.Models.GetByIdAsync(modelId);
        if (model == null)
            return null;

        var apiKeyPlain = _protector.Unprotect(model.EncryptedApiKey);
        var maskedApiKey = FormatApiKey.FromPlaiToFirst6Digits(apiKeyPlain);
        return new ModelResponseWithApiKey
        {
            Id = model.Id,
            BaseUrl = model.BaseUrl,
            ApiKey = maskedApiKey,
            IsActive = model.IsActive,
            ModelName = model.ModelName,
            IsUserExclusive = model.IsUserExclusive,
            ModelLabel = model.ModelLabel,
            Priority = model.Priority,
            ProfileId = model.ProfileId,
        };
    }

    public async Task<IList<ModelResponse>> GetModels(int page, int take = 10, Guid? profileId = null)
    {
        return await _context.Models
            .Where(m => !m.IsDeleted && (profileId == null || m.ProfileId == profileId))
            .OrderBy(m => m.Priority)
            .Skip(page * take)
            .Take(take)
            .ProjectToType<ModelResponse>()
            .ToListAsync();
    }

    public async Task<ModelResponse> CreateModel(CreateModelDto model)
    {
        var lastPriority = await _context.Models.OrderBy(m => m.Priority).Select(x => new { p = x.Priority  }).LastOrDefaultAsync();

        var createdModel = new Model(
            model.BaseUrl,
            model.ModelName,
            model.ModelLabel ?? string.Empty,
            _protector.Protect(model.ApiKey),
            model.Priority,
            model.ProfileId);

        var created = await _context.CreateAsync(createdModel);

        // como tem a prioridade menor que o último, exige rearranjar
        if (model.Priority < lastPriority?.p)
        {
            await UpdatePriority(created.Id, created.Priority);
        }


        return created.Adapt<ModelResponse>();
    }

    public async Task<ModelResponse> UpdateModel(Guid modelId, UpdateModelDto model)
    {
        var foundModel = await _context.Models.GetByIdAsync(modelId);
        if (foundModel == null)
            throw new NotFoundException("Model not found");

        foundModel.Update(
            model.BaseUrl,
            model.ModelName,
            model.ModelLabel ?? string.Empty,
            model.ApiKey,
            model.Priority);

        var final = await _context.UpdateAsync(foundModel);
        return final.Adapt<ModelResponse>();
    }

    public async Task<ModelResponse> UpdatePriority(Guid modelId, int newPriority)
    {
        var model = await _context.Models.GetByIdAsync(modelId);
        if (model == null)
            throw new NotFoundException("Model not found");

        var oldPriority = model.Priority;

        if (oldPriority == newPriority)
            return model.Adapt<ModelResponse>();

        // Validar range
        var total = await _context.Models.CountAsync();
        if (newPriority < 0 || newPriority >= total)
            throw new BadRequestException("Priority can't be bigger than the models list");

        List<Model> toUpdate;

        if (newPriority < oldPriority)
        {
            // Movendo para cima (prioridade menor): itens entre newPriority e oldPriority-1 descem (+1)
            toUpdate = await _context.Models
                .Where(m => m.Priority >= newPriority && m.Priority < oldPriority && m.Id != modelId)
                .ToListAsync();

            foreach (var m in toUpdate)
                m.SetPriority(m.Priority + 1);
        }
        else
        {
            // Movendo para baixo (prioridade maior): itens entre oldPriority+1 e newPriority sobem (-1)
            toUpdate = await _context.Models
                .Where(m => m.Priority > oldPriority && m.Priority <= newPriority && m.Id != modelId)
                .ToListAsync();

            foreach (var m in toUpdate)
                m.SetPriority(m.Priority - 1);
        }

        model.SetPriority(newPriority);

        _context.Models.UpdateRange(toUpdate);
        _context.Models.Update(model);

        await _context.SaveChangesAsync();

        return model.Adapt<ModelResponse>();
    }

    public async Task<bool> DeleteModel(Guid modelId)
    {
        var model = await _context.Models.GetByIdAsync(modelId);

        if (model == null)
            throw new NotFoundException("Model not found");

        return await _context.SoftDeleteAsync(model);
    }
}
