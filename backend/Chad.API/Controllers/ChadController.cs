using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers;

public class ChadController: ControllerBase
{
    protected Guid? ProfileId =>
        Guid.TryParse(Request.Headers["x-profile-id"], out var id)
            ? id
            : null;
}
