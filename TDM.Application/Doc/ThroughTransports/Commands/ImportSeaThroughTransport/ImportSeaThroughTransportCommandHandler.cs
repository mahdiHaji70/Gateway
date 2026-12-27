using FluentValidation;
using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.Manifests.Commands.CreateManifest;
using TDM.Application.Doc.Manifests.DTOs;
using TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport;
using TDM.Application.Doc.ThroughTransports.DTOs;
using TDM.Domain.Enums;
using TDM.Domain.Entities;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportSeaThroughTransport
{
    public class ImportSeaThroughTransportCommandHandler
        : IRequestHandler<ImportSeaThroughTransportCommand, ImportSeaThroughTransportResult>
    {
        private readonly IThroughTransportExternalService _throughTransportExternalService;
        private readonly IManifestExternalService _manifestExternalService;
        private readonly IThroughTransportRepository _throughTransportRepository;
        private readonly IManifestRepository _manifestRepository;
        private readonly IVoyageRepository _voyageRepository;
        private readonly ICommodityRepository _commodityRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly IContainerRepository _containerRepository;
        private readonly ITrafficRepository _trafficRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IRepository<ArrivalType> _arrivalTypeRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateManifestCommand> _manifestValidator;
        private readonly IValidator<CreateThroughTransportCommand> _throughTransportValidator;

        public ImportSeaThroughTransportCommandHandler(
            IThroughTransportExternalService throughTransportExternalService,
            IManifestExternalService manifestExternalService,
            IThroughTransportRepository throughTransportRepository,
            IManifestRepository manifestRepository,
            IVoyageRepository voyageRepository,
            ICommodityRepository commodityRepository,
            IPackageRepository packageRepository,
            IContainerRepository containerRepository,
            ITrafficRepository trafficRepository,
            ICompanyRepository companyRepository,
            IRepository<ArrivalType> arrivalTypeRepository,
            ICountryRepository countryRepository,
            ICityRepository cityRepository,
            IUnitOfWork unitOfWork,
            IValidator<CreateManifestCommand> manifestValidator,
            IValidator<CreateThroughTransportCommand> throughTransportValidator)
        {
            _throughTransportExternalService = throughTransportExternalService;
            _manifestExternalService = manifestExternalService;
            _throughTransportRepository = throughTransportRepository;
            _manifestRepository = manifestRepository;
            _voyageRepository = voyageRepository;
            _commodityRepository = commodityRepository;
            _packageRepository = packageRepository;
            _containerRepository = containerRepository;
            _trafficRepository = trafficRepository;
            _companyRepository = companyRepository;
            _arrivalTypeRepository = arrivalTypeRepository;
            _countryRepository = countryRepository;
            _cityRepository = cityRepository;
            _unitOfWork = unitOfWork;
            _manifestValidator = manifestValidator;
            _throughTransportValidator = throughTransportValidator;
        }

        public async Task<ImportSeaThroughTransportResult> Handle(ImportSeaThroughTransportCommand request, CancellationToken cancellationToken)
        {
            var agreement = await _throughTransportExternalService.GetByIdAsync(request.IpasThroughTransportId, cancellationToken);
            ValidateAgreement(agreement, request.IpasThroughTransportId);

            var manifest = await _manifestExternalService.GetByVoyageAsync(
                agreement.TerminalCode.Trim(), agreement.VoyageNoticeNo.Trim(), agreement.ArrivalVoyageNo.Trim(), cancellationToken);
            ValidateManifest(manifest, agreement);

            var sourceItem = FindManifestItem(manifest, agreement.No);
            ValidateCargoType(agreement, sourceItem.CargoTypeId);

            var createManifest = ImportSeaThroughTransportMapper.MapManifest(manifest);
            var createAgreement = ImportSeaThroughTransportMapper.MapAgreement(agreement, sourceItem);
            await _manifestValidator.ValidateAndThrowAsync(createManifest, cancellationToken);
            await _throughTransportValidator.ValidateAndThrowAsync(createAgreement, cancellationToken);

            var voyage = await GetOrCreateVoyageAsync(createManifest, cancellationToken);
            var localManifest = await GetOrCreateManifestAsync(createManifest, cancellationToken);
            var manifestItem = localManifest.ManifestItems.SingleOrDefault(x => x.IpasItemId == sourceItem.IpasItemId);
            if (manifestItem == null)
                throw new ValidationException("The matching bill of lading is missing from the registered manifest.");

            var transport = await GetOrCreateThroughTransportAsync(createAgreement, voyage, manifestItem, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var isApproved = await _manifestExternalService.SetManifestApproved(manifest.ExternalManifestId);
            if (!isApproved)
                throw new InvalidOperationException("Local records were saved, but manifest approval failed. Retry the same agreement ID.");

            return new ImportSeaThroughTransportResult
            {
                ThroughTransportId = transport.Id,
                VoyageId = voyage.Id,
                ManifestId = localManifest.Id,
                ManifestItemId = manifestItem.Id
            };
        }

        private static void ValidateAgreement(ThroughTransportDto agreement, Guid requestedId)
        {
            if (agreement.Id != requestedId)
                throw new ValidationException("The returned agreement ID does not match the requested ID.");

            // IPAS: 1 = sea, 2 = land.
            if (agreement.TypeId != 1)
                throw new ValidationException("The requested agreement must be a sea through transport (TypeId = 1).");

            if (string.IsNullOrWhiteSpace(agreement.TerminalCode) || string.IsNullOrWhiteSpace(agreement.No))
                throw new ValidationException("Terminal code and agreement number are required.");

            if (string.IsNullOrWhiteSpace(agreement.VoyageNoticeNo) || string.IsNullOrWhiteSpace(agreement.ArrivalVoyageNo))
                throw new ValidationException("Voyage notice number and arrival voyage number are required.");
        }

        private static void ValidateManifest(ManifestDto manifest, ThroughTransportDto agreement)
        {
            if (manifest.ExternalManifestId == Guid.Empty
                || manifest.TerminalCode?.Trim() != agreement.TerminalCode.Trim()
                || manifest.NoticeNo?.Trim() != agreement.VoyageNoticeNo.Trim()
                || manifest.VoyageNo?.Trim() != agreement.ArrivalVoyageNo.Trim())
                throw new ValidationException("The returned manifest does not belong to the agreement terminal and voyage.");
        }

        private static ManifestItemDto FindManifestItem(ManifestDto manifest, string agreementNo)
        {
            var matchingItems = (manifest.ManifestItems ?? Enumerable.Empty<ManifestItemDto>())
                .Where(x => string.Equals(x.ThroughTransportAgreementNo?.Trim(), agreementNo.Trim(), StringComparison.OrdinalIgnoreCase))
                .Take(2).ToList();

            if (matchingItems.Count != 1 || matchingItems[0].IpasItemId == Guid.Empty)
                throw new ValidationException("Exactly one manifest item must match the through-transport agreement number.");

            return matchingItems[0];
        }

        private static void ValidateCargoType(ThroughTransportDto agreement, Guid manifestCargoTypeId)
        {
            var cargoTypes = new List<Guid>();
            if (agreement.BulkList?.Count > 0)
                cargoTypes.Add(CargoTypes.Bulk);
            if (agreement.CargoList?.Count > 0)
                cargoTypes.Add(CargoTypes.GeneralCargo);
            if (agreement.ContainerList?.Count > 0)
                cargoTypes.Add(CargoTypes.Container);

            if (cargoTypes.Count != 1)
                throw new ValidationException("The agreement must contain exactly one cargo category: bulk, general cargo, or containers.");

            if (cargoTypes[0] != manifestCargoTypeId)
                throw new ValidationException("The agreement cargo type does not match its manifest item.");
        }

        private async Task<Voyage> GetOrCreateVoyageAsync(CreateManifestCommand request, CancellationToken cancellationToken)
        {
            var voyage = await _voyageRepository.GetByNoticeAndVoyageNoAsync(request.NoticeNo, request.VoyageNo, cancellationToken);
            if (voyage != null)
                return voyage;

            voyage = new Voyage(request.VoyageNo, request.NoticeNo, request.ETA, request.ETD,
                request.ShipLine, request.ShipAgent, request.VesselName, request.Imo);
            await _voyageRepository.InsertAsync(voyage);
            return voyage;
        }

        private async Task<Manifest> GetOrCreateManifestAsync(CreateManifestCommand request, CancellationToken cancellationToken)
        {
            var manifest = await _manifestRepository.GetByVoyageAsync(request.TerminalCode, request.NoticeNo, request.VoyageNo, cancellationToken);
            if (manifest != null)
            {
                if (manifest.SerialNo != request.SerialNo || manifest.ManifestRegistrationNumber != request.ManifestRegistrationNumber)
                    throw new ValidationException("A different manifest is already registered for this terminal and voyage.");

                return manifest;
            }

            manifest = await BuildManifestAsync(request, cancellationToken);
            await _manifestRepository.InsertAsync(manifest);
            return manifest;
        }

        private async Task<ThroughTransport> GetOrCreateThroughTransportAsync(
            CreateThroughTransportCommand request, Voyage voyage, ManifestItem manifestItem, CancellationToken cancellationToken)
        {
            var transport = await _throughTransportRepository.GetByIpasIdAsync(request.TerminalCode, request.IpasThroughTransportId, cancellationToken);
            if (transport != null)
            {
                if (!string.Equals(transport.No, request.No, StringComparison.OrdinalIgnoreCase)
                    || transport.VoyageId != voyage.Id || transport.ManifestItemId != manifestItem.Id)
                    throw new ValidationException("The existing agreement is linked to a different voyage or manifest item.");

                return transport;
            }

            if (await _throughTransportRepository.ExistsAsync(request.TerminalCode, request.IpasThroughTransportId, request.No, cancellationToken))
                throw new ValidationException($"Through transport '{request.No}' already exists.");

            transport = await BuildThroughTransportAsync(request, voyage, manifestItem, cancellationToken);
            await _throughTransportRepository.InsertAsync(transport);
            return transport;
        }

        private async Task<Manifest> BuildManifestAsync(CreateManifestCommand request, CancellationToken cancellationToken)
        {
            var manifestItems = request.ManifestItems ?? new List<CreateManifestItemCommand>();

            var hsCodes = manifestItems
                .SelectMany(x => x.ManifestGoods ?? Enumerable.Empty<CreateManifestGoodCommand>())
                .Select(x => x.HSCode)
                .Concat(manifestItems
                    .SelectMany(x => x.ManifestContainers ?? Enumerable.Empty<CreateManifestContainerCommand>())
                    .SelectMany(x => x.ManifestContainerGoods ?? Enumerable.Empty<CreateManifestContainerGoodCommand>())
                    .Select(x => x.HSCode))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var packageCodes = manifestItems
                .SelectMany(x => x.ManifestGoods ?? Enumerable.Empty<CreateManifestGoodCommand>())
                .Select(x => x.PackageCode)
                .Concat(manifestItems
                    .SelectMany(x => x.ManifestContainers ?? Enumerable.Empty<CreateManifestContainerCommand>())
                    .SelectMany(x => x.ManifestContainerGoods ?? Enumerable.Empty<CreateManifestContainerGoodCommand>())
                    .Select(x => x.PackageCode))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Append("VL")
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var containerKeys = manifestItems
                .SelectMany(x => x.ManifestContainers ?? Enumerable.Empty<CreateManifestContainerCommand>())
                .Where(x => !string.IsNullOrWhiteSpace(x.ContainerNo) && !string.IsNullOrWhiteSpace(x.ContainerTypeAndSizeCode))
                .Select(x => (x.ContainerNo, x.ContainerTypeAndSizeCode))
                .Distinct()
                .ToList();

            var trafficCodes = manifestItems
                .Select(x => x.TrafficCode)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var nationalIds = manifestItems
                .Select(x => x.ConsigneeNationalId)
                .Concat(manifestItems.Select(x => x.ShipAgentNationalId))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var commodities = await _commodityRepository.GetByHsCodesAsync(hsCodes, cancellationToken);
            var packages = await _packageRepository.GetByCodesAsync(packageCodes, cancellationToken);
            var containers = await _containerRepository.GetByNoAndCodesAsync(containerKeys, cancellationToken);
            var traffics = await _trafficRepository.GetByCodesAsync(trafficCodes, cancellationToken);
            var companies = await _companyRepository.GetByNationalIdsAsync(nationalIds, cancellationToken);

            var commodityDict = commodities.ToDictionary(x => x.HsCode, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var packageDict = packages.ToDictionary(x => x.Code, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var trafficDict = traffics.ToDictionary(x => x.Code, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var companyDict = companies.ToDictionary(x => x.NationalId, x => x.Id, StringComparer.OrdinalIgnoreCase);

            var containerDict = containers.ToDictionary(
                x => (x.No, x.ContainerTypeAndSize.TypeAndSizeCode),
                x => x.Id);

            var manifest = new Manifest(
                request.SerialNo,
                request.ManifestRegistrationNumber,
                request.VoyageNo,
                request.NoticeNo,
                request.ETA,
                request.ETD,
                request.ShipLine,
                request.ShipAgent,
                request.VesselName,
                request.Imo,
                request.TerminalCode);

            foreach (var itemCommand in manifestItems)
            {
                if (!trafficDict.TryGetValue(itemCommand.TrafficCode ?? "", out var trafficId))
                    throw new NotFoundException($"Traffic code '{itemCommand.TrafficCode}' not found.");

                if (!companyDict.TryGetValue(itemCommand.ConsigneeNationalId ?? "", out var consigneeId))
                    throw new NotFoundException($"Consignee ID '{itemCommand.ConsigneeNationalId}' not found.");

                if (!companyDict.TryGetValue(itemCommand.ShipAgentNationalId ?? "", out var shipAgentId))
                    throw new NotFoundException($"Ship Agent ID '{itemCommand.ShipAgentNationalId}' not found.");

                var manifestItem = new ManifestItem(
                    itemCommand.ManifestItemNo,
                    itemCommand.ManifestNo,
                    itemCommand.Consignor,
                    itemCommand.ShipLine,
                    trafficId,
                    consigneeId,
                    shipAgentId,    
                    itemCommand.CargoTypeId,
                    itemCommand.IpasItemId);

                foreach (var goodCommand in itemCommand.ManifestGoods ?? Enumerable.Empty<CreateManifestGoodCommand>())
                {
                    var commodityId = GetCommodityId(goodCommand.HSCode, commodityDict);
                    var packageId = GetPackageId(goodCommand.PackageCode, packageDict);

                    manifestItem.AddManifestGood(new ManifestGood(
                        goodCommand.PackNb,
                        goodCommand.GrossWeight,
                        goodCommand.NetWeight,
                        goodCommand.Volume,
                        goodCommand.BrandName,
                        goodCommand.Description,
                        commodityId,
                        packageId));
                }

                foreach (var containerCommand in itemCommand.ManifestContainers ?? Enumerable.Empty<CreateManifestContainerCommand>())
                {
                    var containerKey = (containerCommand.ContainerNo, containerCommand.ContainerTypeAndSizeCode);
                    if (!containerDict.TryGetValue(containerKey, out var containerId))
                        throw new NotFoundException($"Container '{containerCommand.ContainerNo}' with type '{containerCommand.ContainerTypeAndSizeCode}' not found.");

                    var manifestContainer = new ManifestContainer(
                        containerId,
                        containerCommand.BillOfLadingId,
                        containerCommand.SealNumber,
                        containerCommand.DangerousCode,
                        containerCommand.Classification,
                        containerCommand.IgnitionTemperature,
                        containerCommand.IgnitionTemperatureUnit);

                    foreach (var cgCommand in containerCommand.ManifestContainerGoods ?? Enumerable.Empty<CreateManifestContainerGoodCommand>())
                    {
                        var commodityId = GetCommodityId(cgCommand.HSCode, commodityDict);
                        var packageId = GetPackageId(cgCommand.PackageCode, packageDict);

                        manifestContainer.AddManifestContainerGood(new ManifestContainerGood(
                            cgCommand.PackNb,
                            cgCommand.GrossWeight,
                            cgCommand.NetWeight,
                            packageId,
                            commodityId));
                    }

                    manifestItem.AddManifestContainer(manifestContainer);
                }

                manifest.AddManifestItem(manifestItem);
            }

            return manifest;
        }

        private async Task<ThroughTransport> BuildThroughTransportAsync(
            CreateThroughTransportCommand request, Voyage voyage, ManifestItem manifestItem, CancellationToken cancellationToken)
        {
            var nationalIds = new[] { request.CargoOwnerNationalId, request.CargoOwnerRepNationalId, request.VoyageShippingAgentNationalId }
                .Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()).Distinct().ToList();
            var companies = await _companyRepository.GetByNationalIdsAsync(nationalIds, cancellationToken);
            var companyIds = companies.ToDictionary(x => x.NationalId, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var cargoOwnerId = GetCompanyId(request.CargoOwnerNationalId, companyIds);
            Guid? cargoOwnerRepId = null;
            if (!string.IsNullOrWhiteSpace(request.CargoOwnerRepNationalId))
                cargoOwnerRepId = GetCompanyId(request.CargoOwnerRepNationalId, companyIds);

            var voyageShippingAgentId = GetCompanyId(request.VoyageShippingAgentNationalId, companyIds);
            var arrivalTypes = await _arrivalTypeRepository.GetAllAsync();
            var arrivalType = arrivalTypes?.SingleOrDefault(x => string.Equals(x.Code, request.ArrivalTypeCode.Trim(), StringComparison.OrdinalIgnoreCase));

            if (arrivalType == null)
                throw new NotFoundException($"Arrival type with code '{request.ArrivalTypeCode}' not found.");

            var countryCodes = new[] { request.CountryOriginCode, request.CountryDestinationCode }
                .Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()).Distinct().ToList();
            var countries = await _countryRepository.GetByCodesAsync(countryCodes, cancellationToken);
            var countryIds = countries.ToDictionary(x => x.Code, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var countryOriginId = GetCountryId(request.CountryOriginCode, countryIds);
            var countryDestinationId = GetCountryId(request.CountryDestinationCode, countryIds);
            City? cityOrigin = null;
            if (countryOriginId.HasValue && !string.IsNullOrWhiteSpace(request.CityOriginCode))
                cityOrigin = await _cityRepository.GetByCodeAndCountryAsync(request.CityOriginCode.Trim(), countryOriginId.Value, cancellationToken);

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
                voyage.Id,
                voyageShippingAgentId,
                manifestItem.Id,
                request.DeclarationId);

            foreach (var item in request.ThroughTransportGoods)
            {
                var commodityId = GetCommodityId(item.HSCode, commodityIds);
                var packageId = GetPackageId(item.PackageCode, packageIds);
                var good = new ThroughTransportGood(commodityId, packageId, item.Description,
                    item.GrossWeight, item.NetWeight, item.PackageQuantity, item.Volume, item.BillOfLadingId);

                transport.AddThroughTransportGood(good);
            }

            foreach (var item in request.ThroughTransportContainers)
            {
                if (!containerIds.TryGetValue((item.ContainerNo.Trim(), item.ContainerTypeAndSizeCode.Trim()), out var containerId))
                    throw new NotFoundException($"Container '{item.ContainerNo}' with type '{item.ContainerTypeAndSizeCode}' not found.");

                var container = new ThroughTransportContainer(containerId, item.BillOfLadingId);
                foreach (var good in item.ThroughTransportContainerGoods)
                {
                    var commodityId = GetCommodityId(good.HSCode, commodityIds);
                    var packageId = GetPackageId(good.PackageCode, packageIds);
                    var containerGood = new ThroughTransportContainerGood(commodityId, packageId,
                        good.Description, good.Weight, good.PackageQuantity);

                    container.AddThroughTransportContainerGood(containerGood);
                }

                transport.AddThroughTransportContainer(container);
            }

            return transport;
        }

        private static Guid GetCompanyId(string nationalId, Dictionary<string, Guid> companyIds)
        {
            if (!companyIds.TryGetValue(nationalId.Trim(), out var id))
                throw new NotFoundException($"Company with national ID '{nationalId}' not found.");
            return id;
        }

        private static Guid? GetCountryId(string? code, Dictionary<string, Guid> countryIds)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            if (!countryIds.TryGetValue(code.Trim(), out var id))
                return null;

            return id;
        }

        private static Guid GetCommodityId(string hsCode, Dictionary<string, Guid> commodityIds)
        {
            if (!commodityIds.TryGetValue(hsCode.Trim(), out var id))
                throw new NotFoundException($"HS code '{hsCode}' not found.");
            return id;
        }

        private static string GetPackageCode(string? code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return "VL";

            return code.Trim();
        }

        private static Guid GetPackageId(string? code, Dictionary<string, Guid> packageIds)
        {
            var packageCode = GetPackageCode(code);
            if (!packageIds.TryGetValue(packageCode, out var id))
                throw new NotFoundException($"Package code '{packageCode}' not found.");
            return id;
        }
    }
}


