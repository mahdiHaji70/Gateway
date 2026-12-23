using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Doc.StoreExitDocuments.Commands.CancelStoreExitDocument;
using TDM.Application.Doc.StoreExitDocuments.Commands.CreateStoreExitDocument;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendLandExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument;
using TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDocumentById;
using TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDischargeParents;
using TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDocuments;
using TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitReceiptLookup;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas;
using TDM.Application.Doc.StoreReceipts.Commands.SendVesselLoadingToIpas;

namespace TDM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StoreExitDocumentsController : Controller
    {
        private readonly IMediator _mediator;

        public StoreExitDocumentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("store-receipts")]
        public async Task<IActionResult> GetStoreReceiptLookup(
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetStoreExitReceiptLookupQuery(search, pageNumber, pageSize), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null,
            [FromQuery] Guid? storeReceiptId = null,
            [FromQuery] Guid? stateId = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetStoreExitDocumentsQuery(pageNumber, pageSize, search, dateFrom, dateTo, storeReceiptId, stateId),
                cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStoreExitDocumentByIdQuery(id), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("{id:guid}/discharge-parents")]
        public async Task<IActionResult> GetDischargeParents(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStoreExitDischargeParentsQuery(id), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Issue(
            CreateStoreExitDocumentCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("{id:guid}/validate")]
        public async Task<IActionResult> Validate(
            Guid id,
            ValidateStoreExitDocumentCommand command,
            CancellationToken cancellationToken)
        {
            command.StoreExitDocumentId = id;
            await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(true));
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CancelStoreExitDocumentCommand(id), cancellationToken);
            return Ok(ApiResponse.Success(true));
        }

        [HttpPost("{id:guid}/send-land-exit-delivery-to-ipas")]
        public async Task<IActionResult> SendLandExitDeliveryToIpas(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SendLandExitDeliveryToIpasCommand(id), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }
        [HttpPost("send-vessel-loading-to-ipas/{storeExitDocumentId:guid}")]
        public async Task<IActionResult> SendVesselLoadingToIpas(Guid storeExitDocumentId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SendVesselLoadingToIpasCommand(storeExitDocumentId),
                cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("send-sea-exit-delivery-to-ipas/{storeExitDocumentId:guid}")]
        public async Task<IActionResult> SendSeaExitDeliveryToIpas(Guid storeExitDocumentId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SendSeaExitDeliveryToIpasCommand(storeExitDocumentId),
                cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("send-sea-through-transport-exit-delivery-to-ipas/{storeExitDocumentId:guid}")]
        public async Task<IActionResult> SendSeaThroughTransportExitDeliveryToIpas(Guid storeExitDocumentId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SendThroughTransportExitDeliveryToIpasCommand(storeExitDocumentId),
                cancellationToken);
            return Ok(ApiResponse.Success(result));
        }
    }
}
