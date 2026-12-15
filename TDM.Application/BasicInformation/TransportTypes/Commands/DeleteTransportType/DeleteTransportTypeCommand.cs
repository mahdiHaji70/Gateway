using MediatR;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.DeleteTransportType
{
    public class DeleteTransportTypeCommand:IRequest<bool>
    {
        public Guid Id { get; set; }

        public DeleteTransportTypeCommand(Guid id)
        {
            Id = id;
        }
    }
}
