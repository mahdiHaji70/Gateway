using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport;
using TDM.Application.Doc.ThroughTransports.Queries.GetThroughTransportAgreementNumbers;

namespace TDM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ThroughTransportsController : Controller
    {
        private readonly IMediator _mediator;

        public ThroughTransportsController(IMediator mediator) => _mediator = mediator;

        [HttpGet("request-through-transport-agreement-numbers/{terminalCode}")]
        public async Task<IActionResult> GetThroughTransportAgreementNumbers(
            string terminalCode, CancellationToken cancellationToken, [FromQuery] string? search = null)
        {
            var result = await _mediator.Send(new GetThroughTransportAgreementNumbersQuery(terminalCode, search), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("create-through-transport")]
        public async Task<IActionResult> CreateThroughTransport([FromBody] CreateThroughTransportCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }
    }
}
