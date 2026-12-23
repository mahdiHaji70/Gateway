using MediatR;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.ValidateStoreExitDocument
{
    public class ValidateStoreExitDocumentCommand : IRequest
    {
        public Guid StoreExitDocumentId { get; set; }
        public Guid? ParentOperationId { get; set; }
        public long PackNb { get; set; }
        public decimal Weight { get; set; }
    }
}
