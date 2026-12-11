// using Asp.Versioning;
// using Chad.Domain.Entities;
// using Chad.Domain.Exceptions;
// using Chad.Domain.ValueObjects;
// using Microsoft.AspNetCore.Mvc;
//
// namespace Chad.API.Controllers.V1;
//
// [ApiController]
// [ApiVersion("1.0")]
// [Route("[controller]")]
// public class UserController: ChadController
// {
//     [HttpGet]
//     public IActionResult Get()
//     {
//         throw new NotFoundException("Nãoi achou");
//         return Ok(new User(new Email("victor@gmail"), "asdasda"));
//     }
//
//     [HttpGet("internal")]
//         public IActionResult GetErroNaoMapeado()
//         {
//             throw new ArgumentException("Erro inesperado para dar 500");
//             return Ok(new User(new Email("victor@gmail"), "asdasda"));
//         }
// }
