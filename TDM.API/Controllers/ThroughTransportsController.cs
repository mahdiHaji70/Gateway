using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport;

namespace TDM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ThroughTransportsController : Controller
    {
        private readonly IMediator _mediator;

        public ThroughTransportsController(IMediator mediator) => _mediator = mediator;

        [HttpPost("create-through-transport")]
        public async Task<IActionResult> CreateThroughTransport([FromBody] CreateThroughTransportCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }
    }
}
