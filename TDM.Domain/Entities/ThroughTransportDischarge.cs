using System;
using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class ThroughTransportDischarge : BaseEntity
    {
        public string TerminalCode { get; private set; } = null!;
        public Guid? StoreId { get; private set; }
        public Store? Store { get; private set; }

        public Guid? ThroughTransportGoodId { get; private set; }
        public ThroughTransportGood? ThroughTransportGood { get; private set; }
        public Guid ThroughTransportId { get; private set; }
        public ThroughTransport ThroughTransport { get; private set; } = null!;

        public Guid? ThroughTransportContainerId { get; private set; }
        public ThroughTransportContainer? ThroughTransportContainer { get; private set; } = null!;

        public DateTime DischargeDate { get; private set; }
        public long PackNB { get; private set; }
        public decimal Weight { get; private set; }
        public decimal Volume { get; private set; }

        public bool IsNonPalletized { get; private set; }
        public bool IsDamaged { get; private set; }
        public bool IsVoluminous { get; private set; }
        public bool IsDangerous { get; private set; }

        public string? DangerousCode { get; private set; }
        public string? Classification { get; private set; }

        public decimal? IgnitionTemperature { get; private set; }
        public string? IgnitionTemperatureUnit { get; private set; }

        public Guid? IpasThroughTransportDischargeId { get; private set; }
        public DateTime? IpasThroughTransportDischargeReceivedAt { get; private set; }

        public decimal? Width { get; private set; }
        public decimal? Height { get; private set; }
        public decimal? Length { get; private set; }

        public decimal UnitWeight { get; private set; }

        private ThroughTransportDischarge()
        {
        }

        public ThroughTransportDischarge(
            string terminalCode,
            Guid throughTransportId,
            Guid? throughTransportGoodId,
            Guid? throughTransportContainerId,
            DateTime dischargeDate,
            long packNB,
            decimal weight,
            decimal volume,
            bool isNonPalletized = false,
            bool isDamaged = false,
            bool isVoluminous = false,
            bool isDangerous = false,
            string? dangerousCode = null,
            string? classification = null,
            decimal ignitionTemperature = 0,
            string? ignitionTemperatureUnit = null,
            Guid? ipasThroughTransportDischargeId = null,
            DateTime? ipasThroughTransportDischargeReceivedAt = null,
            decimal unitWeight = 0,
            decimal? width = null,
            decimal? height = null,
            decimal? length = null,
            Guid? storeId = null)
        {
            SetProperty(
                terminalCode,
                throughTransportId,
                throughTransportGoodId,
                throughTransportContainerId,
                dischargeDate,
                packNB,
                weight,
                volume,
                isNonPalletized,
                isDamaged,
                isVoluminous,
                isDangerous,
                dangerousCode,
                classification,
                ignitionTemperature,
                ignitionTemperatureUnit,
                ipasThroughTransportDischargeId,
                ipasThroughTransportDischargeReceivedAt,
                unitWeight,
                width,
                height,
                length,
                storeId);
        }

        public void Update(
            string terminalCode,
            Guid throughTransportId,
            Guid? throughTransportGoodId,
            Guid? throughTransportContainerId,
            DateTime dischargeDate,
            long packNB,
            decimal weight,
            decimal volume,
            bool isNonPalletized = false,
            bool isDamaged = false,
            bool isVoluminous = false,
            bool isDangerous = false,
            string? dangerousCode = null,
            string? classification = null,
            decimal ignitionTemperature = 0,
            string? ignitionTemperatureUnit = null,
            Guid? ipasThroughTransportDischargeId = null,
            DateTime? ipasThroughTransportDischargeReceivedAt = null,
            decimal unitWeight = 0,
            decimal? width = null,
            decimal? height = null,
            decimal? length = null,
            Guid? storeId = null)
        {
            if (IpasThroughTransportDischargeId.HasValue)
                throw new DomainValidationException("A discharge already sent to IPAS cannot be updated.");

            SetProperty(
                terminalCode,
                throughTransportId,
                throughTransportGoodId,
                throughTransportContainerId,
                dischargeDate,
                packNB,
                weight,
                volume,
                isNonPalletized,
                isDamaged,
                isVoluminous,
                isDangerous,
                dangerousCode,
                classification,
                ignitionTemperature,
                ignitionTemperatureUnit,
                ipasThroughTransportDischargeId,
                ipasThroughTransportDischargeReceivedAt,
                unitWeight,
                width,
                height,
                length,
                storeId);
        }

        public void SetIpasReceived(Guid ipasThroughTransportDischargeId, DateTime receivedAt)
        {
            if (ipasThroughTransportDischargeId == Guid.Empty)
                throw new DomainValidationException("IpasThroughTransportDischargeId is required.");

            if (receivedAt == default)
                throw new DomainValidationException("IpasThroughTransportDischargeReceivedAt is required.");

            IpasThroughTransportDischargeId = ipasThroughTransportDischargeId;
            IpasThroughTransportDischargeReceivedAt = receivedAt;
        }

        private void SetProperty(
            string terminalCode,
            Guid throughTransportId,
            Guid? throughTransportGoodId,
            Guid? throughTransportContainerId,
            DateTime dischargeDate,
            long packNB,
            decimal weight,
            decimal volume,
            bool isNonPalletized,
            bool isDamaged,
            bool isVoluminous,
            bool isDangerous,
            string? dangerousCode,
            string? classification,
            decimal ignitionTemperature,
            string? ignitionTemperatureUnit,
            Guid? ipasThroughTransportDischargeId,
            DateTime? ipasThroughTransportDischargeReceivedAt,
            decimal unitWeight,
            decimal? width,
            decimal? height,
            decimal? length,
            Guid? storeId)
        {
            Validate(
                terminalCode,
                throughTransportId,
                throughTransportGoodId,
                throughTransportContainerId,
                dischargeDate,
                packNB,
                weight,
                volume,
                isDangerous,
                dangerousCode,
                ignitionTemperature,
                ignitionTemperatureUnit,
                unitWeight,
                width,
                height,
                length);

            TerminalCode = terminalCode.Trim();
            StoreId = storeId;
            ThroughTransportId = throughTransportId;
            ThroughTransportGoodId = throughTransportGoodId;
            ThroughTransportContainerId = throughTransportContainerId;
            DischargeDate = dischargeDate;
            PackNB = packNB;
            Weight = weight;
            Volume = volume;

            IsNonPalletized = isNonPalletized;
            IsDamaged = isDamaged;
            IsVoluminous = isVoluminous;
            IsDangerous = isDangerous;

            DangerousCode = isDangerous ? dangerousCode?.Trim() : null;
            Classification = classification?.Trim();

            IgnitionTemperature = isDangerous ? ignitionTemperature : 0;
            IgnitionTemperatureUnit = isDangerous
                ? ignitionTemperatureUnit?.Trim()
                : null;

            IpasThroughTransportDischargeId = ipasThroughTransportDischargeId;
            IpasThroughTransportDischargeReceivedAt = ipasThroughTransportDischargeReceivedAt;
            Width = width;
            Height = height;
            Length = length;
            UnitWeight = unitWeight;
        }

        private static void Validate(
            string terminalCode,
            Guid throughTransportId,
            Guid? throughTransportGoodId,
            Guid? throughTransportContainerId,
            DateTime dischargeDate,
            long packNB,
            decimal weight,
            decimal volume,
            bool isDangerous,
            string? dangerousCode,
            decimal ignitionTemperature,
            string? ignitionTemperatureUnit,
            decimal unitWeight,
            decimal? width,
            decimal? height,
            decimal? length)
        {
            if (string.IsNullOrWhiteSpace(terminalCode))
                throw new DomainValidationException("TerminalCode is required.");

            if (throughTransportId == Guid.Empty)
                throw new DomainValidationException("ThroughTransportId is required.");
           
            if (throughTransportGoodId.HasValue == throughTransportContainerId.HasValue
                || throughTransportGoodId == Guid.Empty || throughTransportContainerId == Guid.Empty)
                throw new DomainValidationException("A discharge must reference exactly one through transport good or container.");

            if (dischargeDate == default)
                throw new DomainValidationException("DischargeDate is required.");

            if (dischargeDate > DateTime.UtcNow)
                throw new DomainValidationException("DischargeDate cannot be in the future.");

            if (packNB < 0)
                throw new DomainValidationException("PackNB cannot be negative.");

            if (weight <= 0)
                throw new DomainValidationException("Weight must be greater than zero.");

            if (volume < 0)
                throw new DomainValidationException("Volume cannot be negative.");

            if (unitWeight < 0)
                throw new DomainValidationException("UnitWeight cannot be negative.");

            if (width < 0 || height < 0 || length < 0)
                throw new DomainValidationException("Dimensions cannot be negative.");

            if (isDangerous)
            {
                if (string.IsNullOrWhiteSpace(dangerousCode))
                    throw new DomainValidationException(
                        "DangerousCode is required when cargo is dangerous.");

                if (ignitionTemperature <= 0)
                    throw new DomainValidationException(
                        "IgnitionTemperature must be greater than zero for dangerous cargo.");

                if (string.IsNullOrWhiteSpace(ignitionTemperatureUnit))
                    throw new DomainValidationException(
                        "IgnitionTemperatureUnit is required for dangerous cargo.");
            }
        }
    }
}
