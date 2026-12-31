using Asp.Versioning;
using Chad.Application.DTOs.Model;
using Chad.Application.Interfaces.Services;
using Chad.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("[controller]")]
public class MessageController : ChadController
{
    private readonly IMessageService _messageService;

    public MessageController(IMessageService messageService)
    {
        _messageService = messageService;
    }
}
