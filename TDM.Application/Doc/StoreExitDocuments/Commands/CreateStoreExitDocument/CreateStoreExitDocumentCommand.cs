using MediatR;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.CreateStoreExitDocument
{
    public class CreateStoreExitDocumentCommand : IRequest<Guid>
    {
        public Guid StoreReceiptId { get; set; }
        public string VehicleNumber { get; set; } = string.Empty;
        public Guid LoadingPermitId { get; set; }
        public Guid? VoyageId { get; set; }
        public DateTime Date { get; set; }
    }
}
