using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using System.Xml.Linq;
using TDM.Domain.Common;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class TerminalDischarge : BaseEntity
    {
        public Guid TransportTypeId { get; private set; } = TransportTypes.Yard;
        public TransportType TransportType { get; private set; } = null!;
        public string TerminalCode { get; private set; }
        public Guid StoreId { get; private set; }
        public Store Store { get; private set; } = null!;
        public Guid DeclarationItemId { get; private set; }
        public DeclarationItem DeclarationItem { get; private set; } = null!;
        public string WayBillNo { get; private set; }
        public Guid WayBillId { get; private set; }
        public bool IsDischargeCompleted { get; private set; }
        public DateTime DischargeDate { get; private set; }
        public string VehicleNumber { get; private set; }
        public long PackNB { get; private set; }
        public decimal Weight { get; private set; }
        public decimal Volume { get; private set; }
        public bool IsNonPalletized { get; private set; } = false;
        public bool IsDamaged { get; private set; } = false;
        public bool IsVoluminous { get; private set; } = false;
        public bool IsDangerous { get; private set; } = false;
        public string DangerousCode { get; private set; }
        public string Classification { get; private set; }
        public decimal IgnitionTemperature { get; private set; }
        public string IgnitionTemperatureUnit { get; private set; }
        public Guid? IpasTerminalDischargeId { get; private set; }
        public DateTime? IpasTerminalDischargeReceivedAt { get; private set; }
        public Guid? IssueRequestId { get;  set; }
        public decimal? Width { get; private set; }
        public decimal? Height { get; private set; }
        public decimal? Length { get; private set; }
        public decimal UnitWeight { get; private set; } = 0;

        public TerminalDischarge()
        {
            
        }

        public TerminalDischarge(
     string terminalCode,
     Guid storeId,
     Guid declarationItemId,
     string wayBillNo,
     Guid wayBillId,
     DateTime dischargeDate,
     string vehicleNumber,
     long packNB,
     decimal weight,
     decimal volume,
     Guid cargoTypeId,
     bool isNonPalletized = false,
     bool isDamaged = false,
     bool isVoluminous = false,
     bool isDangerous = false,
     string dangerousCode = null,
     string classification = null,
     decimal ignitionTemperature = 0,
     string ignitionTemperatureUnit = null,
     Guid? issueRequestId = null,
     decimal unitWeight = 0,
     decimal? width = null,
     decimal? height = null,
     decimal? length = null,
            Guid? transportTypeId = null,
            bool isDischargeCompleted = false)
     => SetProperty(terminalCode, storeId, declarationItemId, wayBillNo,
                    wayBillId, dischargeDate, vehicleNumber, packNB, weight, volume, cargoTypeId,
                    isNonPalletized, isDamaged, isVoluminous, isDangerous,
                    dangerousCode, classification, ignitionTemperature, ignitionTemperatureUnit, issueRequestId, unitWeight, width, height, length, transportTypeId ?? TransportTypes.Yard, isDischargeCompleted);

        public void Update(
            string terminalCode,
            Guid storeId,
            Guid declarationItemId,
            string wayBillNo,
            Guid wayBillId,
            DateTime dischargeDate,
            string vehicleNumber,
            long packNB,
            decimal weight,
            decimal volume,
            Guid cargoTypeId,
            bool isNonPalletized = false,
            bool isDamaged = false,
            bool isVoluminous = false,
            bool isDangerous = false,
            string dangerousCode = null,
            string classification = null,
            decimal ignitionTemperature = 0,
            string ignitionTemperatureUnit = null,
            Guid? issueRequestId = null,
            decimal unitWeight = 0,
            decimal? width = null,
            decimal? height = null,
            decimal? length = null,
            Guid? transportTypeId = null,
            bool? isDischargeCompleted = null)
            => SetProperty(terminalCode, storeId, declarationItemId, wayBillNo,
                           wayBillId, dischargeDate, vehicleNumber, packNB, weight, volume, cargoTypeId,
                           isNonPalletized, isDamaged, isVoluminous, isDangerous,
                           dangerousCode, classification, ignitionTemperature, ignitionTemperatureUnit, issueRequestId, unitWeight, width, height, length, transportTypeId ?? TransportTypeId, isDischargeCompleted ?? IsDischargeCompleted);

        private void SetProperty(
            string terminalCode,
            Guid storeId,
            Guid declarationItemId,
            string wayBillNo,
            Guid wayBillId,
            DateTime dischargeDate,
            string vehicleNumber,
            long packNB,
            decimal weight,
            decimal volume,
            Guid cargoTypeId,
            bool isNonPalletized,
            bool isDamaged,
            bool isVoluminous,
            bool isDangerous,
            string dangerousCode,
            string classification,
            decimal ignitionTemperature,
            string ignitionTemperatureUnit,
            Guid? issueRequestId,
            decimal unitWeight,
            decimal? width,
            decimal? height,
            decimal? length,
            Guid transportTypeId,
            bool isDischargeCompleted)
        {
            Validate(terminalCode, storeId, declarationItemId,
                     wayBillNo, wayBillId, dischargeDate, vehicleNumber,
                     packNB, weight, volume, cargoTypeId, isDangerous, dangerousCode,
                     ignitionTemperature, ignitionTemperatureUnit, transportTypeId);

            IsDischargeCompleted = isDischargeCompleted;
            TransportTypeId = transportTypeId;
            TerminalCode = terminalCode;
            StoreId = storeId;
            DeclarationItemId = declarationItemId;
            WayBillNo = wayBillNo;
            WayBillId = wayBillId;
            DischargeDate = dischargeDate;
            VehicleNumber = vehicleNumber;
            PackNB = packNB;
            Weight = weight;
            Volume = volume;
            IsNonPalletized = isNonPalletized;
            IsDamaged = isDamaged;
            IsVoluminous = isVoluminous;
            IsDangerous = isDangerous;
            DangerousCode = dangerousCode;
            Classification = classification;
            IgnitionTemperature = ignitionTemperature;
            IgnitionTemperatureUnit = ignitionTemperatureUnit;
            IssueRequestId = issueRequestId;
            Width = width;
            Height = height;
            Length = length;
            UnitWeight = unitWeight;
        }

        public void SetIpasReceived(Guid ipasTerminalDischargeId, DateTime receivedAt)
        {
            if (ipasTerminalDischargeId != Guid.Empty)
            {
                IpasTerminalDischargeId = ipasTerminalDischargeId;
                IpasTerminalDischargeReceivedAt = receivedAt;
            }
        }

        public void EnsureCanDelete()
        {
            if (IpasTerminalDischargeId.HasValue && IpasTerminalDischargeId.Value != Guid.Empty)
                throw new DomainValidationException("Terminal discharge cannot be deleted after successful submission to IPAS.");
        }

        private void Validate(
            string terminalCode,
            Guid storeId,
            Guid declarationItemId,
            string wayBillNo,
            Guid wayBillId,
            DateTime dischargeDate,
            string vehicleNumber,
            long packNB,
            decimal weight,
            decimal volume,
            Guid cargoTypeId,
            bool isDangerous,
            string dangerousCode,
            decimal ignitionTemperature,
            string ignitionTemperatureUnit,
            Guid transportTypeId)
        {
            if (transportTypeId == Guid.Empty)
                throw new DomainValidationException("TransportTypeId cannot be empty.");
            if (string.IsNullOrWhiteSpace(terminalCode))
                throw new DomainValidationException("TerminalCode is required.");

            if (storeId == Guid.Empty)
                throw new DomainValidationException("StoreId is required.");

            if (declarationItemId == Guid.Empty)
                throw new DomainValidationException("DeclarationItemId is required.");

            if (wayBillId == Guid.Empty)
                throw new DomainValidationException("WayBillId is required.");


            if (string.IsNullOrWhiteSpace(wayBillNo))
                throw new DomainValidationException("WayBillNo is required.");

            if (string.IsNullOrWhiteSpace(vehicleNumber))
                throw new DomainValidationException("VehicleNumber is required.");


            if (dischargeDate == default)
                throw new DomainValidationException("DischargeDate is required.");

            if (dischargeDate > DateTime.UtcNow)
                throw new DomainValidationException("DischargeDate cannot be in the future.");


            if (cargoTypeId != CargoTypes.Bulk && packNB <= 0)
                throw new DomainValidationException("PackNB must be greater than zero for non-bulk cargo.");

            if (weight <= 0)
                throw new DomainValidationException("Weight must be greater than zero.");


            if (isDangerous)
            {
                if (string.IsNullOrWhiteSpace(dangerousCode))
                    throw new DomainValidationException("DangerousCode is required when cargo is dangerous.");

                if (ignitionTemperature <= 0)
                    throw new DomainValidationException("IgnitionTemperature must be greater than zero for dangerous cargo.");

                if (string.IsNullOrWhiteSpace(ignitionTemperatureUnit))
                    throw new DomainValidationException("IgnitionTemperatureUnit is required for dangerous cargo.");
            }
        }
    }
}
