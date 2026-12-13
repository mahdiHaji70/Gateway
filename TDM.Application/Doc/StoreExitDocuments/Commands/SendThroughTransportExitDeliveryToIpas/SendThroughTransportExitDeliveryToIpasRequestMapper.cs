using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas
{
    public static class SendThroughTransportExitDeliveryToIpasRequestMapper
    {
        public static SendThroughTransportExitDeliveryToIpasRequest Map(StoreExitDocument document)
        {
            var operations = document.StoreReceiptOperations.ToList();
            var firstOperation = operations[0];
            var receipt = firstOperation.StoreReceiptHead;

            var request = new SendThroughTransportExitDeliveryToIpasRequest
            {
                StoreExitDocumentId = document.Id,
                VoyageNoticeNo = receipt.ThroughTransport!.Voyage?.NoticeNo ?? receipt.VoyageNoticeNo,
                ThroughTransportsNo = receipt.ThroughTransport.No,
                BillOfLadingId = (receipt.CargoTypeId == CargoTypes.Container
                    ? receipt.ThroughTransport.ThroughTransportContainers.First().BillOfLadingId
                    : receipt.ThroughTransport.ThroughTransportGoods.First().BillOfLadingId).GetValueOrDefault(),
                TerminalCode = receipt.TerminalCode,
                Date = document.IssueDate,
                CarrierType = (int)VehicleTypeCode.Truck,
                CarrierIdNumber = document.VehicleNumber,
            };

            foreach (var operation in operations)
            {
                if (receipt.CargoTypeId == CargoTypes.Container)
                {
                    var container = operation.StoreReceiptContainer!;

                    if (!request.ContainerList.Contains(container.Container.No, StringComparer.OrdinalIgnoreCase))
                        request.ContainerList.Add(container.Container.No);
                    continue;
                }


                var good = operation.StoreReceiptGood!;

                var dangerousSpecification = new ThroughTransportExitDeliveryDangerousSpecification
                {
                    DangerousCode = good.DangerousCode,
                    Classification = good.Classification,
                    IgnitionTemperature = good.IsDangerous ? good.IgnitionTemperature : null,
                    IgnitionTemperatureUnit = good.IgnitionTemperatureUnit
                };

                if (receipt.CargoTypeId == CargoTypes.Bulk)
                {
                    request.BulkList.Add(new ThroughTransportExitDeliveryBulk
                    {
                        HsCode = good.Commodity.HsCode,
                        Description = good.Commodity.Name,
                        Weight = operation.Weight,
                        Volume = operation.Volume,
                        IsDangerous = good.IsDangerous,
                        DangerousNotNoticed = good.DangerousNotNoticed,
                        Remark = good.Remark,
                        DangerousSpecification = dangerousSpecification
                    });
                }
                else
                {

                    request.GeneralCargoList.Add(new ThroughTransportExitDeliveryGeneralCargo
                    {
                        HsCode = good.Commodity.HsCode,
                        Description = good.Commodity.Name,
                        BrandName = good.BrandName,
                        PackageTypeCode = good.Package.Code,
                        PackageType = good.Package.Name,
                        PackageQuantity = operation.PackNb,
                        GrossWeight = operation.UnitWeight,
                        NetWeight = operation.UnitWeight,
                        Width = operation.Width,
                        Height = operation.Height,
                        Length = operation.Length,
                        IsNonPalletized = good.IsNonPalletized,
                        IsDamaged = good.IsDamaged,
                        IsDangerous = good.IsDangerous,
                        IsVoluminous = good.IsVoluminous,
                        IsHeavy = good.IsHeavy,
                        NoBrandName = good.NoBrandName,
                        DangerousNotNoticed = good.DangerousNotNoticed,
                        Remark = good.Remark,
                        DangerousSpecification = dangerousSpecification
                    });
                }
            }

            return request;
        }
    }
}
