using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport;
using TDM.Application.Doc.ThroughTransports.Commands.ImportSeaThroughTransport;
using TDM.Application.Doc.ThroughTransports.Commands.ImportLandThroughTransport;
using TDM.Application.Doc.ThroughTransports.Queries.GetThroughTransportAgreementNumbers;
using TDM.Application.Doc.ThroughTransports.Queries.GetExternalThroughTransportAgreements;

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

        [HttpGet("request-through-transport-agreements/{terminalCode}")]
        public async Task<IActionResult> GetExternalThroughTransportAgreements(
            string terminalCode, CancellationToken cancellationToken, [FromQuery] string? search = null)
        {
            var result = await _mediator.Send(new GetExternalThroughTransportAgreementsQuery(terminalCode, search), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("import-sea-through-transport")]
        public async Task<IActionResult> ImportSeaThroughTransport(
            [FromBody] ImportSeaThroughTransportCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("import-land-through-transport")]
        public async Task<IActionResult> ImportLandThroughTransport(
            [FromBody] ImportLandThroughTransportCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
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
