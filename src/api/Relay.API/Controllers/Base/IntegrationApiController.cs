using Asp.Versioning;

using Microsoft.AspNetCore.Mvc;

namespace Relay.API.Controllers.Base;

[ApiController]
[ApiVersion("1.0")]
[Route("itg/api/v{version:apiVersion}/[controller]")]
public abstract class IntegrationApiController : ControllerBase {
}