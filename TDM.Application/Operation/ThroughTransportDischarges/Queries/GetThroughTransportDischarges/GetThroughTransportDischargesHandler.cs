using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Models;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischarges
{
   
    public class GetThroughTransportDischargesQueryHandler : IRequestHandler<GetThroughTransportDischargesQuery, PagedResult<ThroughTransportDischargeDto>>
    {
        private readonly IThroughTransportDischargeRepository _throughTransportDischargeRepository;
        private readonly IMapper _mapper;

        public GetThroughTransportDischargesQueryHandler(IMapper mapper,
            IThroughTransportDischargeRepository throughTransportDischargeRepository)
        {
            _throughTransportDischargeRepository = throughTransportDischargeRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<ThroughTransportDischargeDto>> Handle(
        GetThroughTransportDischargesQuery request,
        CancellationToken cancellationToken)
        {
            var throughTransportDischarges = await _throughTransportDischargeRepository.GetPagedFilteredAsync(
                request.PageNumber, request.PageSize, request.Search, request.DateFrom, request.DateTo,
                request.ThroughTransportId, request.StoreId, request.ContainerId, cancellationToken);

            return _mapper.Map<PagedResult<ThroughTransportDischargeDto>>(throughTransportDischarges);
        }
    }
}
