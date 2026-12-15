using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.Doc.Declarations.Commands.CreateDeclarationWithDetails
{
    public class CreateDeclarationWithDetailsCommandHandler : IRequestHandler<CreateDeclarationWithDetailsCommand, Guid>
    {
        private readonly IRepository<Declaration> _declarationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICompanyRepository _companyRepository;

        public CreateDeclarationWithDetailsCommandHandler(IUnitOfWork unitOfWork
            , IRepository<Declaration> declarationRepository
            , ICompanyRepository companyRepository)
        {
            _unitOfWork = unitOfWork;
            _declarationRepository = declarationRepository;
            _companyRepository = companyRepository;
        }

        public async Task<Guid> Handle(CreateDeclarationWithDetailsCommand request, CancellationToken cancellationToken)
        {
            var consignee = await _companyRepository.GetAsync(request.ConsigneeId)
                ?? throw new Exception("Consignee not found");

            var declaration = new Declaration(
                request.Number,
                request.Date,
                request.StartDate,
                request.EndDate,
                request.ConsigneeId,
                request.ConsigneerepId,
                request.TrafficId,
                request.Description,
                request.TerminalCode,
                consignee.CompanyType);

            await _declarationRepository.InsertAsync(declaration);

            foreach (var itemCommand in request.DeclarationItems ?? Enumerable.Empty<CreateDeclarationItemCommand>())
            {
                var declarationItem = new DeclarationItem(
                    itemCommand.Quantity,
                    itemCommand.GrossWeight,
                    itemCommand.NetWeight,
                    declaration.Id,
                    itemCommand.CommodityId,
                    itemCommand.PackageId,
                    itemCommand.CargoTypeId);

                foreach (var containerCommand in itemCommand.DeclarationContainers ?? Enumerable.Empty<CreateDeclarationContainerCommand>())
                {
                    var declarationContainer = new DeclarationContainer(containerCommand.ContainerId);

                    foreach (var goodCommand in containerCommand.DeclarationContainerGoods ?? Enumerable.Empty<CreateDeclarationContainerGoodCommand>())
                    {
                        declarationContainer.AddGood(new DeclarationContainerGood(
                            goodCommand.Quantity,
                            goodCommand.Weight,
                            goodCommand.Description,
                            goodCommand.CommodityId,
                            goodCommand.PackageId));
                    }

                    declarationItem.AddContainer(declarationContainer);
                }

                declaration.AddDeclarationItem(declarationItem);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return declaration.Id;
        }
    }
}
