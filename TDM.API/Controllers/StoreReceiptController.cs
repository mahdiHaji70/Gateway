using TDM.Application.Doc.StoreReceipts.Commands.ImportChangeOwnerStoreReceipts;
using TDM.Application.Doc.StoreReceipts.Commands.ImportConsolidatedStoreReceipt;
using TDM.Application.Doc.StoreReceipts.Commands.ImportSplitStoreReceipts;
using TDM.Application.Doc.StoreReceipts.Commands.ConfirmWarehouseReceiptRequest;
using TDM.Application.Doc.StoreReceipts.Queries.GetSplitRequests;
using TDM.Application.Doc.StoreReceipts.Queries.GetConsolidateRequests;
using TDM.Application.Doc.StoreReceipts.Queries.GetChangeOwnerRequests;
using TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptDimensionsRevisionToIpas;
using TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptRevisionToIpas;
using TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptDimensionsRevision;
using TDM.Application.Doc.StoreReceipts.Commands.RegisterStoreReceiptRevision;
using TDM.Application.Doc.StoreReceipts.Commands.SendVesselLoadingToIpas;
using TDM.Application.Doc.StoreExitDocuments.Commands.SendSeaExitDeliveryToIpas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDM.API.Common.Models;
using TDM.Application.Doc.StoreReceipts.Commands.CreateStoreReceipt;
using TDM.Application.Doc.StoreReceipts.Commands.SendIpasStoreAllocation;
using TDM.Application.Doc.StoreReceipts.Queries.GetStoreReceiptByBillOfLadingId;
using TDM.Application.Doc.StoreReceipts.Queries.GetStoreReceiptByStorageAgreementNo;
using TDM.Application.Doc.StoreReceipts.Queries.GetStoreReceiptWarehouses;
using TDM.Application.Doc.StoreReceipts.Queries.GetStoreReceipts;

namespace TDM.API.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StoreReceiptController : Controller
    {
        private readonly IMediator _mediator;

        public StoreReceiptController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("import-change-owner-request")]
        public async Task<IActionResult> ImportChangeOwnerStoreReceipts(
            ImportChangeOwnerStoreReceiptsCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("import-consolidate-request")]
        public async Task<IActionResult> ImportConsolidatedStoreReceipt(
            ImportConsolidatedStoreReceiptCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("import-split-request")]
        public async Task<IActionResult> ImportSplitStoreReceipts(
            ImportSplitStoreReceiptsCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("confirm-request")]
        public async Task<IActionResult> ConfirmWarehouseReceiptRequest(
            [FromBody] ConfirmWarehouseReceiptRequestCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("split-requests")]
        public async Task<IActionResult> GetSplitRequests(
            [FromQuery] string terminalCode,
            [FromQuery] bool isApproved = false,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetSplitRequestsQuery(terminalCode, isApproved), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("consolidate-requests")]
        public async Task<IActionResult> GetConsolidateRequests(
            [FromQuery] string terminalCode,
            [FromQuery] bool isApproved = false,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetConsolidateRequestsQuery(terminalCode, isApproved), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("change-owner-requests")]
        public async Task<IActionResult> GetChangeOwnerRequests(
            [FromQuery] string terminalCode,
            [FromQuery] bool isApproved = false,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetChangeOwnerRequestsQuery(terminalCode, isApproved), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("storeReceipt-by-ipasDeclarationNo/{ipasDeclarationNo}")]
        public async Task<IActionResult> GetStoreReceiptByStorageAgreementNo(string ipasDeclarationNo)
        {
            var result = await _mediator.Send(new GetStoreReceiptByStorageAgreementNoQuery(ipasDeclarationNo));
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("store-receipt-by-bill-of-lading-id/{billOfLadingId:guid}")]
        public async Task<IActionResult> GetStoreReceiptByBillOfLadingId(
            Guid billOfLadingId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetStoreReceiptByBillOfLadingIdQuery(billOfLadingId), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("create-storeReceipt")]
        public async Task<IActionResult> CreateStoreReceipt(
            CreateStoreReceiptCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("register-store-receipt-revision")]
        public async Task<IActionResult> RegisterStoreReceiptRevision(
            RegisterStoreReceiptRevisionCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("register-store-receipt-dimensions-revision")]
        public async Task<IActionResult> RegisterStoreReceiptDimensionsRevision(
            RegisterStoreReceiptDimensionsRevisionCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("send-store-receipt-revision-to-ipas")]
        public async Task<IActionResult> SendStoreReceiptRevisionToIpas(SendStoreReceiptRevisionToIpasCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("send-store-receipt-dimensions-revision-to-ipas")]
        public async Task<IActionResult> SendStoreReceiptDimensionsRevisionToIpas(SendStoreReceiptDimensionsRevisionToIpasCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("storeReceipts")]
        public async Task<IActionResult> GetStoreReceipts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null,
            [FromQuery] Guid? consigneeId = null,
            [FromQuery] Guid? consigneeRepId = null,
            [FromQuery] Guid? trafficId = null,
            [FromQuery] Guid? cargoTypeId = null,
            [FromQuery] string? arrivalTypeCode = null)
        {
            var result = await _mediator.Send(new GetStoreReceiptsQuery(
                pageNumber, pageSize, search, dateFrom, dateTo,
                consigneeId, consigneeRepId, trafficId, cargoTypeId, arrivalTypeCode));
            return Ok(ApiResponse.Success(result));
        }

        [HttpGet("{storeReceiptId:guid}/warehouses")]
        public async Task<IActionResult> GetStoreReceiptWarehouses(
            Guid storeReceiptId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetStoreReceiptWarehousesQuery(storeReceiptId),
                cancellationToken);

            return Ok(ApiResponse.Success(result));
        }

        [HttpPost("send-ipas-store-allocation/{storeReceiptId:guid}")]
        public async Task<IActionResult> SendIpasStoreAllocation(
            Guid storeReceiptId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SendIpasStoreAllocationCommand(storeReceiptId), cancellationToken);
            return Ok(ApiResponse.Success(result));
        }
    }
}
