using TDM.Application.Doc.TallyQuantityVariances.DTOs;
using TDM.Infrastructure.Integrations.Responses;

namespace TDM.Infrastructure.Integrations.Mapper
{
    public static class TallyQuantityVarianceMapper
    {
        public static TallyQuantityVarianceDto Map(TallyQuantityVarianceResponse source)
        {
            return new TallyQuantityVarianceDto
            {
                TerminalCode = source.TerminalCode,
                Id = source.Id,
                VoyageId = source.VoyageId,
                VoyageNoticeNo = source.VoyageNoticeNo,
                Berth = source.Berth,
                Vessel = source.Vessel,
                VoyageShippingLineId = source.VoyageShippingLineId,
                VoyageShippingLine = source.VoyageShippingLine,
                ShippingAgent = source.ShippingAgent,
                ShippingAgentIdNumber = source.ShippingAgentIdNumber,
                IsApproved = source.IsApproved,
                ApprovedAt = source.ApprovedAt,
                IsApprovedByAgent = source.IsApprovedByAgent,
                IsApprovedByOperator = source.IsApprovedByOperator,
                BillOfLadings = source.BillOfLadings.Select(Map).ToList(),
                Approvers = source.Approvers.Select(Map).ToList()
            };
        }

        public static TallyQuantityVarianceBillOfLadingDto Map(TallyQuantityVarianceBillOfLadingResponse source)
        {
            return new TallyQuantityVarianceBillOfLadingDto
            {
                Id = source.Id,
                TallyQuantityVarianceId = source.TallyQuantityVarianceId,
                ShippingLineId = source.ShippingLineId,
                ShippingLine = source.ShippingLine,
                ShippingAgentIdNumber = source.ShippingAgentIdNumber,
                ShippingAgent = source.ShippingAgent,
                CargoManifestId = source.CargoManifestId,
                No = source.No,
                Consignee = source.Consignee,
                Consignor = source.Consignor,
                PackageQuantity = source.PackageQuantity,
                Overage = source.Overage,
                Shortage = source.Shortage,
                ContainerList = source.ContainerList.Select(Map).ToList(),
                GeneralCargoList = source.GeneralCargoList.Select(Map).ToList(),
                BulkList = source.BulkList.Select(Map).ToList()
            };
        }

        public static TallyQuantityVarianceContainerDto Map(TallyQuantityVarianceContainerResponse source)
        {
            return new TallyQuantityVarianceContainerDto
            {
                No = source.No,
                ISOCode = source.ISOCode,
                SealNumber = source.SealNumber,
                VarianceTypeCode = source.VarianceTypeCode,
                VarianceTypeName = source.VarianceTypeName,
                BillOfLadingAmount = source.BillOfLadingAmount,
                DischargeAmount = source.DischargeAmount,
                OverageAmount = source.OverageAmount,
                ShortageAmount = source.ShortageAmount
            };
        }

        public static TallyQuantityVarianceGeneralCargoDto Map(TallyQuantityVarianceGeneralCargoResponse source)
        {
            return new TallyQuantityVarianceGeneralCargoDto
            {
                Id = source.Id,
                Description = source.Description,
                HsCode = source.HsCode,
                PackageTypeCode = source.PackageTypeCode,
                PackageType = source.PackageType,
                PackageQuantity = source.PackageQuantity,
                GrossWeight = source.GrossWeight,
                NetWeight = source.NetWeight,
                BrandName = source.BrandName,
                IsNonPalletized = source.IsNonPalletized,
                IsDamaged = source.IsDamaged,
                IsDangerous = source.IsDangerous,
                Width = source.Width,
                Height = source.Height,
                Length = source.Length,
                IsVoluminous = source.IsVoluminous,
                VarianceTypeCode = source.VarianceTypeCode,
                VarianceTypeName = source.VarianceTypeName,
                BillOfLadingAmount = source.BillOfLadingAmount,
                DischargeAmount = source.DischargeAmount,
                OverageAmount = source.OverageAmount,
                ShortageAmount = source.ShortageAmount
            };
        }

        public static TallyQuantityVarianceBulkDto Map(TallyQuantityVarianceBulkResponse source)
        {
            return new TallyQuantityVarianceBulkDto
            {
                Id = source.Id,
                HsCode = source.HsCode,
                Description = source.Description,
                Weight = source.Weight,
                IsDangerous = source.IsDangerous,
                VarianceTypeCode = source.VarianceTypeCode,
                VarianceTypeName = source.VarianceTypeName,
                BillOfLadingAmount = source.BillOfLadingAmount,
                DischargeAmount = source.DischargeAmount,
                OverageAmount = source.OverageAmount,
                ShortageAmount = source.ShortageAmount
            };
        }

        public static TallyQuantityVarianceApproverDto Map(TallyQuantityVarianceApproverResponse source)
        {
            return new TallyQuantityVarianceApproverDto
            {
                Id = source.Id,
                TallyQuantityVarianceId = source.TallyQuantityVarianceId,
                ShippingAgent = source.ShippingAgent,
                ShippingAgentIdNumber = source.ShippingAgentIdNumber,
                Terminal = source.Terminal,
                ApproveBy = source.ApproveBy,
                ApproveDate = source.ApproveDate
            };
        }
    }
}
