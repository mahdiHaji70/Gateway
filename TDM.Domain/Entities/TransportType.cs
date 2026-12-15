using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class TransportType : BaseEntity
    {
        public string Name { get; private set; }
        public ICollection<TerminalDischarge> TerminalDischarges { get; private set; } = new List<TerminalDischarge>();
        public ICollection<VesselDischarge> VesselDischarges { get; private set; } = new List<VesselDischarge>();

        public TransportType(string name) => SetProperty(name);
        public void Update(string name) => SetProperty(name);

        private void SetProperty(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Name is required.");
            Name = name;
        }
    }
}
