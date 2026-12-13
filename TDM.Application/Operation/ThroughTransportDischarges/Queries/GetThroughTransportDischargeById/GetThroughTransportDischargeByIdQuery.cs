using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Operation.ThroughTransportDischarges.DTOs;

namespace TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischargeById
{
    public record GetThroughTransportDischargeByIdQuery(Guid Id) : IRequest<ThroughTransportDischargeDto>;
}
