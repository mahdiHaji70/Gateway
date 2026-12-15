using MediatR;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.CreateTransportType
{
    public record class CreateTransportTypeCommand : IRequest<Guid>
    {
        public string Name { get; init; }
    }
}
