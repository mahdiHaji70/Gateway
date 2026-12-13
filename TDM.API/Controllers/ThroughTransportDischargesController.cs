using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Operation.ThroughTransportDischarges.Commands.CreateThroughTransportDischarge;
using TDM.Application.Operation.ThroughTransportDischarges.Commands.DeleteThroughTransportDischarge;
using TDM.Application.Operation.ThroughTransportDischarges.Commands.SendThroughTransportDischargeToIpas;
using TDM.Application.Operation.ThroughTransportDischarges.Commands.UpdateThroughTransportDischarge;
using TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischarges;
using TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischargeById;
using TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischargesByThroughTransportId;

namespace TDM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ThroughTransportDischargesController : Controller
    {
        private readonly IMediator _mediator;

        public ThroughTransportDischargesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetThroughTransportDischargeByIdQuery(id));

            return Ok(ApiResponse.Success(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null, [FromQuery] DateTime? dateFrom = null, [FromQuery] DateTime? dateTo = null,
            [FromQuery] Guid? throughTransportId = null, [FromQuery] Guid? storeId = null, 
            [FromQuery] Guid? containerId = null)
        {
            var result = await _mediator.Send(new GetThroughTransportDischargesQuery(
                pageNumber, pageSize, search, dateFrom, dateTo, throughTransportId, storeId, containerId));

            return Ok(ApiResponse.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateThroughTransportDischargeCommand command, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);

            return Ok(ApiResponse.Success(id));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateThroughTransportDischargeCommand command, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);

            return Ok(ApiResponse.Success(id));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteThroughTransportDischargeCommand(id), cancellationToken);

            return Ok(ApiResponse.Success(true, "Through transport discharge deleted"));
        }

        [HttpGet("by-through-transport/{throughTransportId:guid}")]
        public async Task<IActionResult> GetByThroughTransport(Guid throughTransportId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetThroughTransportDischargesByThroughTransportIdQuery(throughTransportId), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("send-to-ipas/{throughTransportId:guid}")]
        public async Task<IActionResult> SendToIpas(Guid throughTransportId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SendThroughTransportDischargeToIpasCommand(throughTransportId), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }
    }
}
