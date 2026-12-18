using Asp.Versioning;
using Chad.Application.DTOs.Model;
using Chad.Application.Interfaces.Services;
using Chad.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("[controller]")]
public class ModelController : ChadController
{
    private readonly IModelService _modelService;

    public ModelController(IModelService modelService)
    {
        _modelService = modelService;
    }

    [HttpGet("{modelId}")]
    [ProducesResponseType(typeof(ModelResponseWithApiKey), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid modelId)
    {
        return Ok(await _modelService.GetModel(modelId));
    }


    [HttpGet()]
    [ProducesResponseType(typeof(IList<ModelResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] int page = 0, [FromQuery] int take = 10, [FromQuery] Guid? exclusiveForProfileId = null)
    {
        return Ok(await _modelService.GetModels(page, take, exclusiveForProfileId));
    }

    [HttpPost("")]
    [ProducesResponseType(typeof(ModelResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateModelDto model)
    {
        return Ok(await _modelService.CreateModel(model));
    }



    [HttpPut("{modelId}")]
    [ProducesResponseType(typeof(ModelResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid modelId, [FromBody] UpdateModelDto model)
    {
        return Ok(await _modelService.UpdateModel(modelId, model));
    }

    [HttpPatch("{modelId}/Priority")]
    [ProducesResponseType(typeof(ModelResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePriority(Guid modelId, [FromBody] UpdatePriority model)
    {
        return Ok(await _modelService.UpdatePriority(modelId, model.NewPriority));
    }

    [HttpDelete("{modelId}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid modelId)
    {
        return Ok(await _modelService.DeleteModel(modelId));
    }
}
