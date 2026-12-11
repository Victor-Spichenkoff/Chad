using Asp.Versioning;
using Chad.Domain.Entities;
using Chad.Domain.Exceptions;
using Chad.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("[controller]")]
public class ProfileController: ChadController
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new User(new Email("victor@gmail"), "asdasda"));
    }

    [HttpGet("me")]
    public IActionResult GetMe()
    {
        Log.LogInformation("PROFILE>:" + ProfileId);
        Console.WriteLine("PROFILE>:" + ProfileId);
        return Ok(new User(new Email("victor@gmail"), "asdasda"));
    }


    [HttpGet("internal")]
        public IActionResult GetErroNaoMapeado([FromHeader] string profileName)
        {
            Console.WriteLine("PROFILE>:" + profileName);
            return Ok(new User(new Email("victor@gmail"), "asdasda"));
            throw new ArgumentException("Erro inesperado para dar 500");
        }
}
