using FluentValidation;
using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.Declarations.Commands.CreateDeclarationWithDetails;
using TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport;
using TDM.Application.Doc.ThroughTransports.DTOs;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.ThroughTransports.Commands.ImportLandThroughTransport
{
    public class ImportLandThroughTransportCommandHandler
        : IRequestHandler<ImportLandThroughTransportCommand, ImportLandThroughTransportResult>
    {
        private readonly IThroughTransportExternalService _externalService;
        private readonly IThroughTransportRepository _throughTransportRepository;
        private readonly IDeclarationRepository _declarationRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ITrafficRepository _trafficRepository;
        private readonly ICommodityRepository _commodityRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly IContainerRepository _containerRepository;
        private readonly IRepository<ArrivalType> _arrivalTypeRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateThroughTransportCommand> _throughTransportValidator;
        private readonly IValidator<CreateDeclarationWithDetailsCommand> _declarationValidator;

        public ImportLandThroughTransportCommandHandler(
            IThroughTransportExternalService externalService,
            IThroughTransportRepository throughTransportRepository,
            IDeclarationRepository declarationRepository,
            ICompanyRepository companyRepository,
            ITrafficRepository trafficRepository,
            ICommodityRepository commodityRepository,
            IPackageRepository packageRepository,
            IContainerRepository containerRepository,
            IRepository<ArrivalType> arrivalTypeRepository,
            ICountryRepository countryRepository,
            ICityRepository cityRepository,
            IUnitOfWork unitOfWork,
            IValidator<CreateThroughTransportCommand> throughTransportValidator,
            IValidator<CreateDeclarationWithDetailsCommand> declarationValidator)
        {
            _externalService = externalService;
            _throughTransportRepository = throughTransportRepository;
            _declarationRepository = declarationRepository;
            _companyRepository = companyRepository;
            _trafficRepository = trafficRepository;
            _commodityRepository = commodityRepository;
            _packageRepository = packageRepository;
            _containerRepository = containerRepository;
            _arrivalTypeRepository = arrivalTypeRepository;
            _countryRepository = countryRepository;
            _cityRepository = cityRepository;
            _unitOfWork = unitOfWork;
            _throughTransportValidator = throughTransportValidator;
            _declarationValidator = declarationValidator;
        }

        public async Task<ImportLandThroughTransportResult> Handle(ImportLandThroughTransportCommand request, CancellationToken cancellationToken)
        {
            var agreement = await _externalService.GetByIdAsync(request.IpasThroughTransportId, cancellationToken);
            ValidateAgreement(agreement, request.IpasThroughTransportId);

            var existing = await _throughTransportRepository.GetByIpasIdAsync(agreement.TerminalCode.Trim(), agreement.Id, cancellationToken);
            if (existing != null)
                return await GetExistingResultAsync(existing, agreement);

            var cargoTypeId = GetCargoTypeId(agreement);
            var createAgreement = ImportLandThroughTransportMapper.MapAgreement(agreement, cargoTypeId);
            await _throughTransportValidator.ValidateAndThrowAsync(createAgreement, cancellationToken);

            if (await _throughTransportRepository.ExistsAsync(createAgreement.TerminalCode, agreement.Id, createAgreement.No, cancellationToken))
                throw new ValidationException($"Through transport '{createAgreement.No}' already exists.");
            if (await _declarationRepository.ExistsByNumberAsync(createAgreement.TerminalCode, createAgreement.No, cancellationToken))
                throw new ValidationException($"Declaration '{createAgreement.No}' already exists.");

            var nationalIds = new[] { createAgreement.CargoOwnerNationalId, createAgreement.CargoOwnerRepNationalId }
                .Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()).Distinct().ToList();
            var companies = await _companyRepository.GetByNationalIdsAsync(nationalIds, cancellationToken);
            var companyByNationalId = companies.ToDictionary(x => x.NationalId, StringComparer.OrdinalIgnoreCase);
            var cargoOwner = GetCompany(createAgreement.CargoOwnerNationalId, companyByNationalId);
            Guid? cargoOwnerRepId = null;
            if (!string.IsNullOrWhiteSpace(createAgreement.CargoOwnerRepNationalId))
                cargoOwnerRepId = GetCompany(createAgreement.CargoOwnerRepNationalId, companyByNationalId).Id;
            if (cargoOwner.CompanyType != CompanyType.Person && !cargoOwnerRepId.HasValue)
                throw new ValidationException("A cargo owner representative is required for creating this declaration.");

            var transport = await BuildThroughTransportAsync(createAgreement, cargoOwner.Id, cargoOwnerRepId, cancellationToken);
            var trafficId = await GetTrafficIdAsync(agreement.CustomsProcedureCode.Trim(), cancellationToken);
            var createDeclaration = ImportLandThroughTransportMapper.MapDeclaration(agreement, transport, trafficId);
            await _declarationValidator.ValidateAndThrowAsync(createDeclaration, cancellationToken);

            var declaration = await BuildDeclarationAsync(createDeclaration, cargoOwner.CompanyType);
            transport.SetDeclaration(declaration);
            await _throughTransportRepository.InsertAsync(transport);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapResult(transport, declaration);
        }

        private static void ValidateAgreement(ThroughTransportDto agreement, Guid requestedId)
        {
            if (agreement.Id != requestedId)
                throw new ValidationException("The returned agreement ID does not match the requested ID.");
            if (agreement.TypeId != 2)
                throw new ValidationException("The requested agreement must be a land through transport (TypeId = 2).");
            if (string.IsNullOrWhiteSpace(agreement.TerminalCode) || string.IsNullOrWhiteSpace(agreement.No))
                throw new ValidationException("Terminal code and agreement number are required.");
            if (string.IsNullOrWhiteSpace(agreement.CustomsProcedureCode))
                throw new ValidationException("Customs procedure code is required for creating the declaration.");
        }

        private static Guid GetCargoTypeId(ThroughTransportDto agreement)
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
            return cargoTypes[0];
        }

        private async Task<ImportLandThroughTransportResult> GetExistingResultAsync(ThroughTransport transport, ThroughTransportDto agreement)
        {
            if (!transport.DeclarationId.HasValue || transport.ManifestItemId.HasValue || transport.VoyageId.HasValue
                || !string.Equals(transport.No, agreement.No.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("The existing agreement is not linked to the expected declaration.");

            var declaration = await _declarationRepository.GetAsync(transport.DeclarationId.Value);
            if (declaration == null || declaration.TerminalCode != transport.TerminalCode
                || declaration.ConsigneeId != transport.CargoOwnerId
                || !string.Equals(declaration.Number, transport.No, StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("The existing declaration does not match the agreement.");
            return MapResult(transport, declaration);
        }

        private async Task<Guid> GetTrafficIdAsync(string code, CancellationToken cancellationToken)
        {
            var traffics = await _trafficRepository.GetByCodesAsync(new[] { code }, cancellationToken);
            var traffic = traffics.SingleOrDefault(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
            if (traffic == null)
                throw new NotFoundException($"Traffic with code '{code}' not found.");
            return traffic.Id;
        }

        private async Task<ThroughTransport> BuildThroughTransportAsync(
            CreateThroughTransportCommand request, Guid cargoOwnerId, Guid? cargoOwnerRepId, CancellationToken cancellationToken)
        {
            var arrivalTypes = await _arrivalTypeRepository.GetAllAsync();
            var arrivalType = arrivalTypes?.SingleOrDefault(x => x.Code.Trim() == request.ArrivalTypeCode);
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

            var containerGoods = request.ThroughTransportContainers.SelectMany(x => x.ThroughTransportContainerGoods).ToList();
            var hsCodes = request.ThroughTransportGoods.Select(x => x.HSCode).Concat(containerGoods.Select(x => x.HSCode))
                .Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var packageCodes = request.ThroughTransportGoods.Select(x => x.PackageCode).Concat(containerGoods.Select(x => x.PackageCode))
                .Select(GetPackageCode).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var containerKeys = request.ThroughTransportContainers.Select(x => (x.ContainerNo.Trim(), x.ContainerTypeAndSizeCode.Trim())).Distinct().ToList();
            var commodities = await _commodityRepository.GetByHsCodesAsync(hsCodes, cancellationToken);
            var packages = await _packageRepository.GetByCodesAsync(packageCodes, cancellationToken);
            var containers = await _containerRepository.GetByNoAndCodesAsync(containerKeys, cancellationToken);
            var commodityIds = commodities.ToDictionary(x => x.HsCode, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var packageIds = packages.ToDictionary(x => x.Code, x => x.Id, StringComparer.OrdinalIgnoreCase);
            var containerIds = containers.ToDictionary(x => (x.No, x.ContainerTypeAndSize.TypeAndSizeCode), x => x.Id);

            var transport = new ThroughTransport(request.TerminalCode, request.IpasThroughTransportId, request.No,
                request.CargoTypeId, cargoOwnerId, cargoOwnerRepId, arrivalType.Id, countryOriginId, cityOrigin?.Id,
                countryDestinationId, request.Port, request.IssueDate, request.FromDate, request.ToDate,
                request.CustomsProcedureCode, request.CustomsProcedure, null, null);

            foreach (var item in request.ThroughTransportGoods)
            {
                var good = new ThroughTransportGood(GetCommodityId(item.HSCode, commodityIds), GetPackageId(item.PackageCode, packageIds),
                    item.Description, item.GrossWeight, item.NetWeight, item.PackageQuantity, item.Volume);
                transport.AddThroughTransportGood(good);
            }
            foreach (var item in request.ThroughTransportContainers)
            {
                if (!containerIds.TryGetValue((item.ContainerNo.Trim(), item.ContainerTypeAndSizeCode.Trim()), out var containerId))
                    throw new NotFoundException($"Container '{item.ContainerNo}' with type '{item.ContainerTypeAndSizeCode}' not found.");
                var container = new ThroughTransportContainer(containerId);
                foreach (var good in item.ThroughTransportContainerGoods)
                    container.AddThroughTransportContainerGood(new ThroughTransportContainerGood(
                        GetCommodityId(good.HSCode, commodityIds), GetPackageId(good.PackageCode, packageIds),
                        good.Description, good.Weight, good.PackageQuantity));
                transport.AddThroughTransportContainer(container);
            }
            return transport;
        }

        private async Task<Declaration> BuildDeclarationAsync(CreateDeclarationWithDetailsCommand request, CompanyType companyType)
        {
            var declaration = new Declaration(request.Number, request.Date, request.StartDate, request.EndDate,
                request.ConsigneeId, request.ConsigneerepId, request.TrafficId, request.Description, request.TerminalCode, companyType);
            await _declarationRepository.InsertAsync(declaration);

            foreach (var item in request.DeclarationItems)
            {
                var declarationItem = new DeclarationItem(item.Quantity, item.GrossWeight, item.NetWeight,
                    declaration.Id, item.CommodityId, item.PackageId, item.CargoTypeId);
                foreach (var container in item.DeclarationContainers)
                {
                    var declarationContainer = new DeclarationContainer(container.ContainerId);
                    foreach (var good in container.DeclarationContainerGoods)
                        declarationContainer.AddGood(new DeclarationContainerGood(good.Quantity, good.Weight,
                            good.Description, good.CommodityId, good.PackageId));
                    declarationItem.AddContainer(declarationContainer);
                }
                declaration.AddDeclarationItem(declarationItem);
            }
            return declaration;
        }

        private static Company GetCompany(string nationalId, Dictionary<string, Company> companies)
        {
            if (!companies.TryGetValue(nationalId.Trim(), out var company))
                throw new NotFoundException($"Company with national ID '{nationalId}' not found.");
            return company;
        }

        private static Guid? GetCountryId(string? code, Dictionary<string, Guid> countryIds)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;
            if (!countryIds.TryGetValue(code.Trim(), out var id))
                throw new NotFoundException($"Country with code '{code}' not found.");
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
            return string.IsNullOrWhiteSpace(code) ? "VL" : code.Trim();
        }

        private static Guid GetPackageId(string? code, Dictionary<string, Guid> packageIds)
        {
            var packageCode = GetPackageCode(code);
            if (!packageIds.TryGetValue(packageCode, out var id))
                throw new NotFoundException($"Package code '{packageCode}' not found.");
            return id;
        }

        private static ImportLandThroughTransportResult MapResult(ThroughTransport transport, Declaration declaration)
        {
            return new ImportLandThroughTransportResult
            {
                ThroughTransportId = transport.Id,
                DeclarationId = declaration.Id,
                DeclarationNumber = declaration.Number
            };
        }
    }
}
