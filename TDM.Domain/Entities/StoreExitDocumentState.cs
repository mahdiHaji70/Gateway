using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class StoreExitDocumentState : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string Code { get; private set; } = string.Empty;
        public ICollection<StoreExitDocument> StoreExitDocuments { get; private set; } = new List<StoreExitDocument>();

        private StoreExitDocumentState()
        {
        }

        public StoreExitDocumentState(string name, string code)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Name is required.");
            if (string.IsNullOrWhiteSpace(code))
                throw new DomainValidationException("Code is required.");

            Name = name;
            Code = code;
        }

        public void Update(string name, string code)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Name is required.");
            if (string.IsNullOrWhiteSpace(code))
                throw new DomainValidationException("Code is required.");

            Name = name;
            Code = code;
        }
    }
}
