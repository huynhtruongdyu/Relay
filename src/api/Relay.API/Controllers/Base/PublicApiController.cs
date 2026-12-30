using Microsoft.AspNetCore.Mvc;

namespace Relay.API.Controllers.Base;

[ApiController]
[Route("pub/api/v{version:apiVersion}/[controller]")]
public abstract class PublicApiController : ControllerBase {
}

[ApiController]
[Route("pub/api/v{version:apiVersion}/[controller]")]
public abstract class PublicApiV2Controller : ControllerBase
{
}