namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests
{
    public class ContainerVesselDischargeRevisionRequestDto
    {
        public string ContainerNo { get; set; } = null!;
        public string ContainerTypeAndSizeCode { get; set; } = null!;
        public string SealNumber { get; set; } = null!;
        public string? Remark { get; set; }
        public bool IsDangerous { get; set; }
        public bool DangerousNotNoticed { get; set; }

        public DangerousSpecificationVesselDischargeRevisionRequestDto DangerousSpecification { get; set; } = new();
        public VesselDischargeRevisionSpecificationRequestDto DischargeSpecification { get; set; } = new();
    }
}
