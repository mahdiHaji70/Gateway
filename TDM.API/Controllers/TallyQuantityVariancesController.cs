using TDM.Application.Doc.TallyQuantityVariances.Commands.ConfirmTallyQuantityVariance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Doc.TallyQuantityVariances.Queries.GetTallyQuantityVarianceByVoyageId;

namespace TDM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TallyQuantityVariancesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TallyQuantityVariancesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm(
            [FromBody] ConfirmTallyQuantityVarianceCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("by-voyage/{voyageId:guid}")]
        public async Task<IActionResult> GetByVoyageId(Guid voyageId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetTallyQuantityVarianceByVoyageIdQuery(voyageId), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }
    }
}
