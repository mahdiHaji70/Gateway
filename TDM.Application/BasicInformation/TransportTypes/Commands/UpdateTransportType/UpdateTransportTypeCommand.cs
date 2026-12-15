using MediatR;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.UpdateTransportType
{
    public record class UpdateTransportTypeCommand:IRequest<Guid>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

      
    }
}
