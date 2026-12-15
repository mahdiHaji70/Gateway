using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Doc.Declarations.Commands.CreateDeclaration;
using TDM.Application.Doc.Declarations.Commands.CreateDeclarationWithDetails;
using TDM.Application.Doc.Declarations.Commands.RemoveDeclaration;
using TDM.Application.Doc.Declarations.Commands.RequestIpasDeclarationId;
using TDM.Application.Doc.Declarations.Commands.UpdateDeclaration;
using TDM.Application.Doc.Declarations.Queries.GetDeclarationById;
using TDM.Application.Doc.Declarations.Queries.GetDeclarationLookup;
using TDM.Application.Doc.Declarations.Queries.GetDeclarations;


namespace TDM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DeclarationsController : Controller
    {
        private readonly IMediator _mediator;

        public DeclarationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetDeclarationByIdQuery(id));

            return Ok(ApiResponse.Success(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] Guid? trafficId = null,
            [FromQuery] Guid? consigneeId = null,
            [FromQuery] Guid? consigneeRepId = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null)
        {
            var result = await _mediator.Send(new GetDeclarationsQuery(
                pageNumber, pageSize, search, trafficId, consigneeId, consigneeRepId, dateFrom, dateTo));

            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> GetLookup(
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(new GetDeclarationLookupQuery(search, pageNumber, pageSize));
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDeclarationCommand command, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);

            return Ok(ApiResponse.Success(id));
        }

        [HttpPost("create-declaration-with-items-and-containers")]
        public async Task<IActionResult> CreateWithDetails([FromBody] CreateDeclarationWithDetailsCommand command, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);

            return Ok(ApiResponse.Success(id));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateDeclarationCommand command, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);

            return Ok(ApiResponse.Success(id));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteDeclarationCommand(id), cancellationToken);

            return Ok(ApiResponse.Success(true, "Declaration deleted"));
        }

        [HttpPost("request-ipas-declaration-id/{declarationId:guid}")]
        public async Task<IActionResult> RequestVerifierId(Guid declarationId)
        {
            var result = await _mediator.Send(new IpasDeclarationIdCommand(declarationId));
            return Ok(ApiResponse.Success(result));
        }
    }
}
