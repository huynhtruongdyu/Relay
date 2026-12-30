using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Relay.API.Controllers.Base;

[Route("pub/api/[controller]")]
[ApiController]
public abstract class PublicApiController : ControllerBase {
}