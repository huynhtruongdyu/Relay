using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Relay.API.Controllers.Base;

[Route("int/api/[controller]")]
[ApiController]
public abstract class InternalApiController : ControllerBase {
}