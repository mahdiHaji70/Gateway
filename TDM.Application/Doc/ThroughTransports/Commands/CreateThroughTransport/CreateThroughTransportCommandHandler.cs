using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport
{
    public class CreateThroughTransportCommandHandler : IRequestHandler<CreateThroughTransportCommand, Guid>
    {
        private readonly IThroughTransportRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommodityRepository _commodityRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly IContainerRepository _containerRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IRepository<ArrivalType> _arrivalTypeRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IVoyageRepository _voyageRepository;

        public CreateThroughTransportCommandHandler(IThroughTransportRepository repository, IUnitOfWork unitOfWork,
            ICommodityRepository commodityRepository, IPackageRepository packageRepository, IContainerRepository containerRepository,
            ICompanyRepository companyRepository, IRepository<ArrivalType> arrivalTypeRepository,
            ICountryRepository countryRepository, ICityRepository cityRepository, IVoyageRepository voyageRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _commodityRepository = commodityRepository;
            _packageRepository = packageRepository;
            _containerRepository = containerRepository;
            _companyRepository = companyRepository;
            _arrivalTypeRepository = arrivalTypeRepository;
            _countryRepository = countryRepository;
            _cityRepository = cityRepository;
            _voyageRepository = voyageRepository;
        }

        public async Task<Guid> Handle(CreateThroughTransportCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.ExistsAsync(request.TerminalCode.Trim(), request.IpasThroughTransportId, request.No.Trim(), cancellationToken))
                throw new Exception($"Through transport '{request.No}' already exists.");

            var nationalIds = new[] { request.CargoOwnerNationalId, request.CargoOwnerRepNationalId, request.VoyageShippingAgentNationalId }
                .Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()).Distinct().ToList();
            var companies = await _companyRepository.GetByNationalIdsAsync(nationalIds, cancellationToken);
            var companyIds = companies.ToDictionary(x => x.NationalId, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var cargoOwnerId = GetCompanyId(request.CargoOwnerNationalId, companyIds);
            Guid? cargoOwnerRepId = string.IsNullOrWhiteSpace(request.CargoOwnerRepNationalId)
                ? null : GetCompanyId(request.CargoOwnerRepNationalId, companyIds);

            Guid? voyageShippingAgentId = null;
            if (!string.IsNullOrWhiteSpace(request.VoyageShippingAgentNationalId))
                voyageShippingAgentId = GetCompanyId(request.VoyageShippingAgentNationalId, companyIds);
            var arrivalTypes = await _arrivalTypeRepository.GetAllAsync();
            var arrivalType = arrivalTypes?.SingleOrDefault(x => string.Equals(x.Code, request.ArrivalTypeCode.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw new NotFoundException($"Arrival type with code '{request.ArrivalTypeCode}' not found.");

            Voyage? voyage = null;
            if (arrivalType.Code.Trim() == ((int)ArrivalTypeCode.MarineSide).ToString() || request.ManifestItemId.HasValue)
            {
                voyage = await _voyageRepository.GetByNoticeAndVoyageNoAsync(
                    request.VoyageNoticeNo.Trim(), request.ArrivalVoyageNo.Trim(), cancellationToken)
                    ?? throw new NotFoundException($"Voyage with notice number '{request.VoyageNoticeNo}' and voyage number '{request.ArrivalVoyageNo}' not found.");
            }

            var countryCodes = new[] { request.CountryOriginCode, request.CountryDestinationCode }
                .Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()).Distinct().ToList();
            var countries = await _countryRepository.GetByCodesAsync(countryCodes, cancellationToken);
            var countryIds = countries.ToDictionary(x => x.Code, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var countryOriginId = GetCountryId(request.CountryOriginCode, countryIds);
            var countryDestinationId = GetCountryId(request.CountryDestinationCode, countryIds);
            var cityOrigin = countryOriginId.HasValue && !string.IsNullOrWhiteSpace(request.CityOriginCode)
                ? await _cityRepository.GetByCodeAndCountryAsync(request.CityOriginCode.Trim(), countryOriginId.Value, cancellationToken)
                : null;

            var hsCodes = request.ThroughTransportGoods.Select(x => x.HSCode)
                .Concat(request.ThroughTransportContainers.SelectMany(x => x.ThroughTransportContainerGoods).Select(x => x.HSCode))
                .Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var packageCodes = request.ThroughTransportGoods.Select(x => x.PackageCode)
                .Concat(request.ThroughTransportContainers.SelectMany(x => x.ThroughTransportContainerGoods).Select(x => x.PackageCode))
                .Select(GetPackageCode).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var containerKeys = request.ThroughTransportContainers
                .Select(x => (x.ContainerNo.Trim(), x.ContainerTypeAndSizeCode.Trim())).Distinct().ToList();

            var commodities = await _commodityRepository.GetByHsCodesAsync(hsCodes, cancellationToken);
            var packages = await _packageRepository.GetByCodesAsync(packageCodes, cancellationToken);
            var containers = await _containerRepository.GetByNoAndCodesAsync(containerKeys, cancellationToken);
            var commodityIds = commodities.ToDictionary(x => x.HsCode, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var packageIds = packages.ToDictionary(x => x.Code, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var containerIds = containers.ToDictionary(x => (x.No, x.ContainerTypeAndSize.TypeAndSizeCode), x => x.Id);

            var transport = new ThroughTransport(
                request.TerminalCode,
                request.IpasThroughTransportId,
                request.No,
                request.CargoTypeId,
                cargoOwnerId,
                cargoOwnerRepId,
                arrivalType.Id,
                countryOriginId,
                cityOrigin?.Id,
                countryDestinationId,
                request.Port,
                request.IssueDate,
                request.FromDate,
                request.ToDate,
                request.CustomsProcedureCode,
                request.CustomsProcedure,
                voyage?.Id,
                voyageShippingAgentId,
                request.ManifestItemId,
                request.DeclarationId);

            foreach (var item in request.ThroughTransportGoods)
                transport.AddThroughTransportGood(new ThroughTransportGood(GetCommodityId(item.HSCode, commodityIds),
                    GetPackageId(item.PackageCode, packageIds), item.Description, item.GrossWeight, item.NetWeight, item.PackageQuantity, item.Volume, item.BillOfLadingId));

            foreach (var item in request.ThroughTransportContainers)
            {
                if (!containerIds.TryGetValue((item.ContainerNo.Trim(), item.ContainerTypeAndSizeCode.Trim()), out var containerId))
                    throw new NotFoundException($"Container '{item.ContainerNo}' with type '{item.ContainerTypeAndSizeCode}' not found.");

                var container = new ThroughTransportContainer(containerId, item.BillOfLadingId);
                foreach (var good in item.ThroughTransportContainerGoods)
                    container.AddThroughTransportContainerGood(new ThroughTransportContainerGood(GetCommodityId(good.HSCode, commodityIds),
                        GetPackageId(good.PackageCode, packageIds), good.Description, good.Weight, good.PackageQuantity));
                transport.AddThroughTransportContainer(container);
            }

            await _repository.InsertAsync(transport);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return transport.Id;
        }

        private static Guid GetCompanyId(string nationalId, Dictionary<string, Guid> companyIds)
        {
            if (!companyIds.TryGetValue(nationalId.Trim(), out var id))
                throw new NotFoundException($"Company with national ID '{nationalId}' not found.");
            return id;
        }

        private static Guid? GetCountryId(string? code, Dictionary<string, Guid> countryIds)
            => !string.IsNullOrWhiteSpace(code) && countryIds.TryGetValue(code.Trim(), out var id) ? id : null;

        private static Guid GetCommodityId(string hsCode, Dictionary<string, Guid> commodityIds)
        {
            if (!commodityIds.TryGetValue(hsCode.Trim(), out var id))
                throw new NotFoundException($"HS code '{hsCode}' not found.");
            return id;
        }

        private static string GetPackageCode(string? code) => string.IsNullOrWhiteSpace(code) ? "VL" : code.Trim();

        private static Guid GetPackageId(string? code, Dictionary<string, Guid> packageIds)
        {
            var packageCode = GetPackageCode(code);
            if (!packageIds.TryGetValue(packageCode, out var id))
                throw new NotFoundException($"Package code '{packageCode}' not found.");
            return id;
        }
    }
}
