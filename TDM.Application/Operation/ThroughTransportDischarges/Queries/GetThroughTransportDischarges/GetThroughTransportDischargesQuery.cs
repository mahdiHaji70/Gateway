using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Common.Models;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischarges
{
    public record GetThroughTransportDischargesQuery(
        int PageNumber = 1, int PageSize = 10, string? Search = null,
        DateTime? DateFrom = null, DateTime? DateTo = null,
        Guid? ThroughTransportId = null, Guid? StoreId = null, Guid? ContainerId = null) : IRequest<PagedResult<ThroughTransportDischargeDto>>;
}
