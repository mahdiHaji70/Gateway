using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.CreateStoreExitDocumentState;
using TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.RemoveStoreExitDocumentState;
using TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.UpdateStoreExitDocumentState;
using TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStateById;
using TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStateLookup;
using TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStates;

namespace TDM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StoreExitDocumentStatesController : Controller
    {
        private readonly IMediator _mediator;

        public StoreExitDocumentStatesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetStoreExitDocumentStatesQuery(pageNumber, pageSize, search), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> GetLookup(
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetStoreExitDocumentStateLookupQuery(search, pageNumber, pageSize), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStoreExitDocumentStateByIdQuery(id), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateStoreExitDocumentStateCommand command,
            CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(id));
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateStoreExitDocumentStateCommand command,
            CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(id));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteStoreExitDocumentStateCommand(id), cancellationToken);
            return Ok(ApiResponse.Success(true, "Store exit document state deleted"));
        }
    }
}
