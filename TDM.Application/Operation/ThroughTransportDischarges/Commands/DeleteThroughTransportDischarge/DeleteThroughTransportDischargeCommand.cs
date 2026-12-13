using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.DeleteThroughTransportDischarge
{
   
    public class DeleteThroughTransportDischargeCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public DeleteThroughTransportDischargeCommand(Guid id)
        {
            Id = id;
        }
    }
}
