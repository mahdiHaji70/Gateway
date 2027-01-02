using ExternalIntegration.Service.Application.Shared;
using ExternalIntegration.Service.Domain.Entities;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Config;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Requests;
using ExternalIntegration.Service.Infrastructure.Integrations.PMO.Responses;
using ExternalIntegration.Service.Sync.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using TOS.Services.Gateway.Infrastructure.Integrations.PMO.Requests;

namespace ExternalIntegration.Service.Infrastructure.Integrations.PMO.Client
{
    public class PmoClient : IPmoClient
    {
        private readonly IPmoRequestExecutor _requestExecutor;
        private readonly PmoServiceNames _serviceNames;
        private readonly string _userName;
        private readonly string _password;

        public PmoClient(IPmoRequestExecutor requestExecutor,
            IOptions<PmoServiceNames> serviceNames,
            IConfiguration configuration)
        {
            _requestExecutor = requestExecutor;
            _serviceNames = serviceNames.Value;
            _userName = configuration["ServiceProviderConfig:PMO:Username"]!;
            _password = configuration["ServiceProviderConfig:PMO:Password"]!;
        }
        public async Task<Response<bool>> ConfirmWarehouseReceiptRequest(WarehouseReceiptRequestConfirmationDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.Confirmation)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                    new Parameter { ParameterName = nameof(dto.RequestId), ParameterValue = dto.RequestId },
                    new Parameter { ParameterName = nameof(dto.IsApproved), ParameterValue = dto.IsApproved },
                    new Parameter { ParameterName = nameof(dto.Description), ParameterValue = dto.Description }
                }).Build();

            return await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
        }

        public async Task<Response<IEnumerable<SplitRequestDto>>> GetSplitRequests(SplitRequestQueryDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.Splitrequests)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                    new Parameter { ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                    new Parameter { ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate }
                }).Build();

            return await _requestExecutor.PostAsync<IEnumerable<SplitRequestDto>>(request, dto.TerminalCode);
        }

        public async Task<Response<IEnumerable<ConsolidateRequestDto>>> GetConsolidateRequests(ConsolidateRequestQueryDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.Consolidaterequests)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                    new Parameter { ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                    new Parameter { ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate }
                }).Build();

            return await _requestExecutor.PostAsync<IEnumerable<ConsolidateRequestDto>>(request, dto.TerminalCode);
        }

        public async Task<Response<IEnumerable<ChangeOwnerRequestDto>>> GetChangeOwnerRequests(ChangeOwnerRequestQueryDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.Changeownerrequests)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                    new Parameter { ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                    new Parameter { ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate }
                }).Build();

            return await _requestExecutor.PostAsync<IEnumerable<ChangeOwnerRequestDto>>(request, dto.TerminalCode);
        }

        public async Task<Response<IEnumerable<GoodwayBillResponseDto>>> GetGoodwayBill(PmoDateRangeDto dto)
        {
            var request = new PmoRequestBuilder()
            .WithCredential(_userName, _password)
            .WithService(_serviceNames.GoodwayBills)
            .WithParameters(new List<Parameter>
            {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },

            }).Build();

            var response = await _requestExecutor.PostAsync<IEnumerable<GoodwayBillResponseDto>>(request, dto.TerminalCode);

            return response;
        }

        public async Task<Response<CreateStorageAgreementResponseDto>> CreateStorageAgreement(CreateStorageAgreementRequestDto dto)
        {
            var request = new PmoRequestBuilder()
            .WithCredential(_userName, _password)
            .WithService(_serviceNames.CreateStorageAgreement)
            .WithParameters(new List<Parameter>
            {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                new Parameter{ ParameterName = nameof(dto.AgreementDate), ParameterValue = dto.AgreementDate.ToString("yyyy-MM-ddTHH:mm:ss")  },
                new Parameter{ ParameterName = nameof(dto.StartDate ), ParameterValue = dto.StartDate.ToString("yyyy-MM-ddTHH:mm:ss")  },
                new Parameter{ParameterName = nameof(dto.FinishDate), ParameterValue = dto.FinishDate.ToString("yyyy-MM-ddTHH:mm:ss") },
                new Parameter{ParameterName = nameof(dto.CustomsProcedureCode), ParameterValue = dto.CustomsProcedureCode},
                new Parameter{ParameterName = nameof(dto.WorkflowRemark), ParameterValue = dto.WorkflowRemark},
                new Parameter{ParameterName =nameof(dto.Owner),ParameterValue = JsonConvert.SerializeObject(dto.Owner)},
                new Parameter { ParameterName =nameof(dto.OwnerRep),ParameterValue = JsonConvert.SerializeObject(dto.OwnerRep)}

            }).Build();

            var response = await _requestExecutor.PostAsync<CreateStorageAgreementResponseDto>(request, dto.TerminalCode);
            return response;
        }

        public async Task<Response<StorageAgreementResponseDto>> GetStorageAgreement(GetStorageAgreementDto dto)
        {
            var request = new PmoRequestBuilder()
           .WithCredential(_userName, _password)
           .WithService(_serviceNames.GetStorageAgreement)
           .WithParameters(new List<Parameter>
           {
                new Parameter{ ParameterName = nameof(dto.AgreementNo), ParameterValue = dto.AgreementNo },
           }).Build();

            var response = await _requestExecutor.PostAsync<StorageAgreementResponseDto>(request, dto.TerminalCode);
            return response;
        }

        public async Task<Response<bool>> DeleteStorageAgreement(DeleteStorageAgreementDto dto)
        {
            var request = new PmoRequestBuilder()
          .WithCredential(_userName, _password)
          .WithService(_serviceNames.DeleteStorageAgreement)
          .WithParameters(new List<Parameter>
          {
                new Parameter{ ParameterName = nameof(dto.No), ParameterValue = dto.No },
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode }
          }).Build();

            var response = await _requestExecutor.PostAsync<bool>(request);
            return response;
        }
        public async Task<Response<IEnumerable<DischargePermitResponseDto>>> GetDischargePermit(PmoDateRangeDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.DischargPermit)
                .WithParameters(new List<Parameter>
                {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },

                }).Build();


            var response = await _requestExecutor.PostAsync<IEnumerable<DischargePermitResponseDto>>(request, dto.TerminalCode);

            return response;

        }

        public async Task<Response<Guid>> TruckTerminalDischarge(TruckTerminalDischargeRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.TruckTerminalDis)
                .WithParameters(new List<Parameter>
                {
                new Parameter{ParameterName = nameof(model.TerminalCode), ParameterValue = model.TerminalCode },
                new Parameter{ParameterName = nameof(model.AgreementNo), ParameterValue = model.AgreementNo  },
                new Parameter{ParameterName = nameof(model.WaybillNo ), ParameterValue = model.WaybillNo  },
                new Parameter{ParameterName = nameof(model.WaybillId), ParameterValue = model.WaybillId},
                new Parameter{ParameterName = nameof(model.DischargeDate), ParameterValue = model.DischargeDate.ToString("yyyy-MM-ddTHH:mm:ss")},
                new Parameter{ParameterName = nameof(model.TruckPlateNumber), ParameterValue = model.TruckPlateNumber},
                new Parameter{ParameterName = nameof(model.TruckEmptyWeight), ParameterValue = model.TruckEmptyWeight},
                new Parameter{ParameterName = nameof(model.TruckFullWeight), ParameterValue = model.TruckFullWeight},
                new Parameter{ParameterName = nameof(model.Tallyman), ParameterValue = model.Tallyman},
                new Parameter{ParameterName =nameof(model.GateInDateTime),ParameterValue = model.GateInDateTime.ToString("yyyy-MM-ddTHH:mm:ss")},
                new Parameter{ParameterName =nameof(model.GateOutDateTime),ParameterValue = model.GateOutDateTime.ToString("yyyy-MM-ddTHH:mm:ss")},
                new Parameter{ParameterName =nameof(model.GeneralCargoList),
                    ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList.Select( s=>
                                new {
                s.HSCode,
                s.Description,
                s.BrandName,
                s.PackageTypeCode ,
                s.PackageType,
                s.PackageQuantity ,
                s.GrossWeight  ,
                s.NetWeight,
                s.IsNonPalletized ,
                s.IsDamaged,
                s.IsDangerous,
                s.Width,
                s.Height,
                s.Length,
                s.IsVoluminous,
                s.Remark,
                s.DangerousSpecification
                                }
                                ))},
                new Parameter { ParameterName =nameof(model.BulkList),
                    ParameterValue = JsonConvert.SerializeObject( model.BulkList.Select( s=>
                                new {
                s.HSCode,
                s.Description,
                s.Weight,
                s.Volume,
                s.ISDangerous,
                s.DangerousNotNoticed,
                s.DangerousSpecification,
                s.Remark,
                                }
                                ))},
                new Parameter { ParameterName =nameof(model.ContainerList),
                    ParameterValue = JsonConvert.SerializeObject(model.ContainerList.Select( s=>
                               new {
                s.ContainerNo,
                s.ContainerTypeAndSizeCode,
                s.SealNumber,
                s.Remark,
                s.DangerousSpecification

                                }
                                ))}
                }).Build();

            var response = await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);

            return response;
        }

        public async Task<Response<IEnumerable<IssueRequestResponseDto>>> GetIssueRequest(PmoDateRangeDto dto)
        {
            var request = new PmoRequestBuilder()
            .WithCredential(_userName, _password)
            .WithService(_serviceNames.Issuerequests)
            .WithParameters(new List<Parameter>
            {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },

            }).Build();

            var response = await _requestExecutor.PostAsync<IEnumerable<IssueRequestResponseDto>>(request, dto.TerminalCode);

            return response;
        }

        public async Task<Response<GetDataWithPagingDto<VoyageResponseDto>>> GetVoyages(PmoDateRangeWithPagingDto dto)
        {
            var request = new PmoRequestBuilder()
              .WithCredential(_userName, _password)
              .WithService(_serviceNames.GetVoyages)
              .WithParameters(new List<Parameter>
              {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },
                new Parameter{ ParameterName = nameof(dto.PageIndex), ParameterValue = dto.PageIndex },
                new Parameter{ ParameterName = nameof(dto.PageSize), ParameterValue = dto.PageSize },
              }).Build();

            var response = await _requestExecutor.PostAsync<GetDataWithPagingDto<VoyageResponseDto>>(request, dto.TerminalCode);

            return response;
        }
        public async Task<Response<VoyageResponseDto>> GetVoyageByNoticeNo(VoyageByNoticeNoRequestDto dto)
        {
            var request = new PmoRequestBuilder()
               .WithCredential(_userName, _password)
               .WithService(_serviceNames.GetVoyagesByNoticeN)
               .WithParameters(new List<Parameter>
               {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.NoticeNo), ParameterValue = dto.NoticeNo }
               }).Build();

            var response = await _requestExecutor.PostAsync<VoyageResponseDto>(request);

            return response;
        }

        public async Task<Response<string>> IssueRequestConfirmation(IssueRequestConfirmationRequestDto dto)
        {
            var request = new PmoRequestBuilder()
          .WithCredential(_userName, _password)
          .WithService(_serviceNames.Confirmation)
          .WithParameters(new List<Parameter>
          {
                new Parameter {ParameterName = nameof(dto.TerminalCode),ParameterValue = dto.TerminalCode},
                new Parameter {ParameterName = nameof(dto.RequestId),ParameterValue= dto.RequestId},
                new Parameter {ParameterName = nameof(dto.IsApproved),ParameterValue= dto.IsApproved},
                new Parameter {ParameterName = nameof(dto.Description),ParameterValue= dto.Description}
              }).Build();
            var response = await _requestExecutor.PostAsync<string>(request, dto.TerminalCode);
            return response;
        }

        public async Task<Response<IEnumerable<StoreReceiptResponseDto>>> GetStoreReceipts(PmoDateRangeWithPagingDto dto)
        {
            var request = new PmoRequestBuilder()
          .WithCredential(_userName, _password)
          .WithService(_serviceNames.WRinquiry)
          .WithParameters(new List<Parameter>
          {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },
                new Parameter{ ParameterName = nameof(dto.PageIndex), ParameterValue = dto.PageIndex },
                new Parameter{ ParameterName = nameof(dto.PageSize), ParameterValue = dto.PageSize },

          }).Build();

            var response = await _requestExecutor.PostAsync<GetDataWithPagingDto<StoreReceiptResponseDto>>(request, dto.TerminalCode);

            var finalResult = new Response<IEnumerable<StoreReceiptResponseDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Errors = response.Errors,
                Data = response.Data?.Items
            };

            return finalResult;
        }

        public async Task<Response<bool>> SendStoreReceiptAllocation(SendStoreReceiptAllocationRequestDto dto)
        {
            var request = new PmoRequestBuilder()
            .WithCredential(_userName, _password)
            .WithService(_serviceNames.WReceiptsAllocation)
            .WithParameters(new List<Parameter>
            {
              new Parameter{ParameterName = nameof(dto.WarehouseReceiptId), ParameterValue = dto.WarehouseReceiptId},
              new Parameter{ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
               new Parameter { ParameterName =nameof(dto.ContainerList),
                  ParameterValue = JsonConvert.SerializeObject( dto.ContainerList.Select( s=>
                              new {
              s.OperationDate,
              s.StorageAreaCode,
              s.ContainerNo,
              s.Quantity
                              }
                              ))},
              new Parameter { ParameterName =nameof(dto.GeneralCargoList),
                  ParameterValue = JsonConvert.SerializeObject(dto.GeneralCargoList.Select( s=>
                             new {
              s.OperationDate,
              s.StorageAreaCode,
              s.GeneralCargo

                              }
                              ))},
              new Parameter { ParameterName =nameof(dto.BulkList),
                  ParameterValue = JsonConvert.SerializeObject(dto.BulkList.Select( s=>
                             new {
              s.OperationDate,
              s.StorageAreaCode,
              s.Bulk

                              }
                              ))}
               }).Build();
            var response = await _requestExecutor.PostAsync<bool>(request);
            return response;
        }

        public async Task<Response<bool>> SendWarehouseReceiptAllocation(WarehouseReceiptAllocationRequestDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.WReceiptsAllocation)
                .WithParameters(new List<Parameter>
                {
                    new() { ParameterName = nameof(dto.WarehouseReceiptId), ParameterValue = dto.WarehouseReceiptId },
                    new() { ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                    new() { ParameterName = nameof(dto.GeneralCargoList), ParameterValue = JsonConvert.SerializeObject(dto.GeneralCargoList) },
                    new() { ParameterName = nameof(dto.BulkList), ParameterValue = JsonConvert.SerializeObject(dto.BulkList) },
                    new() { ParameterName = nameof(dto.ContainerList), ParameterValue = JsonConvert.SerializeObject(dto.ContainerList) }
                })
                .Build();

            return await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
        }


        public async Task<Response<IEnumerable<ManifestResponseDto>>> GetManifests(PmoDateRangeWithPagingDto dto)
        {
            var request = new PmoRequestBuilder()
          .WithCredential(_userName, _password)
          .WithService(_serviceNames.Manifests)
          .WithParameters(new List<Parameter>
          {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },
                new Parameter{ ParameterName = nameof(dto.PageIndex), ParameterValue = dto.PageIndex },
                new Parameter{ ParameterName = nameof(dto.PageSize), ParameterValue = dto.PageSize },

          }).Build();

            var response = await _requestExecutor.PostAsync<GetDataWithPagingDto<ManifestResponseDto>>(request, dto.TerminalCode);

            var finalResult = new Response<IEnumerable<ManifestResponseDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Errors = response.Errors,
                Data = response.Data.Items
            };

            return finalResult;
        }

        public async Task<Response<IEnumerable<ManifestChangeResponseDto>>> GetManifestChanges(PmoDateRangeWithPagingDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.ManifestChange)
                .WithParameters(new List<Parameter>
                {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },

                }).Build();


            var response = await _requestExecutor.PostAsync<GetDataWithPagingDto<ManifestChangeResponseDto>>(request, dto.TerminalCode);

            var finalResult = new Response<IEnumerable<ManifestChangeResponseDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Errors = response.Errors,
                Data = response.Data.Items
            };

            return finalResult;
        }

        public async Task<Response<ManifestResponseDto>> GetManifestById(Guid id, string terminalCode)
        {
            var request = new PmoRequestBuilder()
          .WithCredential(_userName, _password)
          .WithService(_serviceNames.ManifestChangeDetail)
          .WithParameters(new List<Parameter>
          {
                new Parameter{ ParameterName = nameof(id), ParameterValue = id}
          }).Build();

            var response = await _requestExecutor.PostAsync<ManifestResponseDto>(request, terminalCode);

            return response;
        }

        public async Task<Response<IEnumerable<ThroughTransportResponseDto>>> GetThroughTransports(PmoDateRangeWithPagingDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.ThroughTransports)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                    new Parameter { ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                    new Parameter { ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },
                    new Parameter { ParameterName = nameof(dto.PageIndex), ParameterValue = dto.PageIndex },
                    new Parameter { ParameterName = nameof(dto.PageSize), ParameterValue = dto.PageSize }
                }).Build();

            var response = await _requestExecutor.PostAsync<GetDataWithPagingDto<ThroughTransportResponseDto>>(request, dto.TerminalCode);
            return new Response<IEnumerable<ThroughTransportResponseDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Errors = response.Errors,
                Data = response.Data?.Items
            };
        }

        public async Task<Response<IEnumerable<TallyQuantityVarianceResponseDto>>> GetTallyQuantityVariances(TallyQuantityVarianceQueryRequestDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.TallyQuantityV)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = "TerminalCode", ParameterValue = dto.TerminalCode },
                    new Parameter { ParameterName = "FromDate", ParameterValue = dto.FromDate },
                    new Parameter { ParameterName = "ToDate", ParameterValue = dto.ToDate },
                    new Parameter { ParameterName = "PageIndex", ParameterValue = dto.PageIndex },
                    new Parameter { ParameterName = "PageSize", ParameterValue = dto.PageSize }
                }).Build();

            var response = await _requestExecutor.PostAsync<GetDataWithPagingDto<TallyQuantityVarianceResponseDto>>(request, dto.TerminalCode);
            return new Response<IEnumerable<TallyQuantityVarianceResponseDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Errors = response.Errors,
                Data = response.Data?.Items
            };
        }

        public async Task<Response<bool>> ConfirmTallyQuantityVariance(TallyQuantityVarianceConfirmationRequestDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.TallyQuantityVar)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = "Id", ParameterValue = dto.Id },
                    new Parameter { ParameterName = "terminalCode", ParameterValue = dto.TerminalCode }
                }).Build();

            return await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
        }

        public async Task<Response<bool>> SendDeliveryReturn(DeliveryReturnRequestDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.DeliveriesReturns)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = "transactionId", ParameterValue = dto.TransactionId },
                    new Parameter { ParameterName = "transactionNo", ParameterValue = dto.TransactionNo },
                    new Parameter { ParameterName = "date", ParameterValue = dto.Date.ToString("yyyy-MM-ddTHH:mm:ss.fffK", System.Globalization.CultureInfo.InvariantCulture) },
                    new Parameter { ParameterName = "remark", ParameterValue = dto.Remark },
                    new Parameter { ParameterName = "GeneralCargoList", ParameterValue = JsonConvert.SerializeObject(dto.GeneralCargoList) },
                    new Parameter { ParameterName = "BulkList", ParameterValue = JsonConvert.SerializeObject(dto.BulkList) },
                    new Parameter { ParameterName = "ContainerList", ParameterValue = JsonConvert.SerializeObject(dto.ContainerList) }
                }).Build();

            return await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
        }

        public async Task<Response<ContainerAllocationsResponseDto>> GetContainerAllocations(ContainerAllocationsQueryRequestDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.ContainerAllocations)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = "TerminalCode", ParameterValue = dto.TerminalCode },
                    new Parameter { ParameterName = "VoyageNoticeNo", ParameterValue = dto.VoyageNoticeNo }
                }).Build();

            return await _requestExecutor.PostAsync<ContainerAllocationsResponseDto>(request, dto.TerminalCode);
        }

        public async Task<Response<bool>> SendVoyageDischargingCompletion(VoyageDischargingCompletionRequestDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.VoyagesDischarging)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(dto.NoticeNo), ParameterValue = dto.NoticeNo }
                }).Build();

            return await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
        }

        public async Task<Response<bool>> SendVoyageLoadingCompletion(VoyageLoadingCompletionRequestDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.VoyagesLoading)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(dto.NoticeNo), ParameterValue = dto.NoticeNo }
                }).Build();

            return await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
        }

        public async Task<Response<Guid>> SendStoreReceiptRevision(StoreReceiptRevisionRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.WarehouseReceiptRevisions)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = "id", ParameterValue = model.Id },
                    new Parameter { ParameterName = "date", ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss.fffK", System.Globalization.CultureInfo.InvariantCulture) },
                    new Parameter { ParameterName = "terminalCode", ParameterValue = model.TerminalCode },
                    new Parameter { ParameterName = "remark", ParameterValue = model.Remark },
                    new Parameter { ParameterName = "ContainerList", ParameterValue = JsonConvert.SerializeObject(model.ContainerList) },
                    new Parameter { ParameterName = "GeneralCargoList", ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList) },
                    new Parameter { ParameterName = "BulkList", ParameterValue = JsonConvert.SerializeObject(model.BulkList) }
                }).Build();

            return await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);
        }

        public async Task<Response<Guid>> SendStoreReceiptDimensionsRevision(StoreReceiptDimensionsRevisionRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.WarehouseReceiptDimensionsRevisions)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = "WarehouseReceiptNo", ParameterValue = model.WarehouseReceiptNo },
                    new Parameter { ParameterName = "TerminalCode", ParameterValue = model.TerminalCode },
                    new Parameter { ParameterName = "Date", ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss.fffK", System.Globalization.CultureInfo.InvariantCulture) },
                    new Parameter { ParameterName = "Remark", ParameterValue = model.Remark },
                    new Parameter { ParameterName = "Goods", ParameterValue = JsonConvert.SerializeObject(model.Goods) }
                }).Build();

            return await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);
        }

        public async Task<Response<Guid>> SendThroughTransportDelivery(ThroughTransportDeliveryRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.ThroughTransportDeliveries)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(model.Date), ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.VoyageNoticeNo), ParameterValue = model.VoyageNoticeNo },
                    new Parameter { ParameterName = nameof(model.ThroughTransportsNo), ParameterValue = model.ThroughTransportsNo },
                    new Parameter { ParameterName = nameof(model.BillOfLadingId), ParameterValue = model.BillOfLadingId },
                    new Parameter { ParameterName = nameof(model.CarrierIdNumber), ParameterValue = model.CarrierIdNumber },
                    new Parameter { ParameterName = nameof(model.CarrierType), ParameterValue = model.CarrierType },
                    new Parameter { ParameterName = nameof(model.Remark), ParameterValue = model.Remark! },
                    new Parameter { ParameterName = nameof(model.BulkList), ParameterValue = JsonConvert.SerializeObject(model.BulkList) },
                    new Parameter { ParameterName = nameof(model.GeneralCargoList), ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList) },
                    new Parameter { ParameterName = nameof(model.ContainerList), ParameterValue = JsonConvert.SerializeObject(model.ContainerList) }
                }).Build();

            var response = await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);
            return response;
        }

        public async Task<Response<Guid>> SendVesselLoading(VesselLoadingRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.VesselLoadings)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(model.Date), ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.VoyageId), ParameterValue = model.VoyageId },
                    new Parameter { ParameterName = nameof(model.StartTime), ParameterValue = model.StartTime.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.FinishTime), ParameterValue = model.FinishTime.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.CarrierIdNumber), ParameterValue = model.CarrierIdNumber },
                    new Parameter { ParameterName = nameof(model.CarrierType), ParameterValue = model.CarrierType },
                    new Parameter { ParameterName = nameof(model.TallyMan), ParameterValue = model.TallyMan },
                    new Parameter { ParameterName = nameof(model.Remark), ParameterValue = model.Remark! },
                    new Parameter { ParameterName = nameof(model.GeneralCargoList), ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList) },
                    new Parameter { ParameterName = nameof(model.BulkList), ParameterValue = JsonConvert.SerializeObject(model.BulkList) },
                    new Parameter { ParameterName = nameof(model.ContainerList), ParameterValue = JsonConvert.SerializeObject(model.ContainerList) }
                }).Build();

            var response = await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);
            return response;
        }

        public async Task<Response<Guid>> SendTallySubmission(TallySubmissionRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.TallySubmission)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(model.LoadingPermitId), ParameterValue = model.LoadingPermitId },
                    new Parameter { ParameterName = nameof(model.TerminalCode), ParameterValue = model.TerminalCode },
                    new Parameter { ParameterName = nameof(model.Date), ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.VehicleTypeId), ParameterValue = model.VehicleTypeId },
                    new Parameter { ParameterName = nameof(model.VehicleNo), ParameterValue = model.VehicleNo },
                    new Parameter { ParameterName = nameof(model.LoadingStart), ParameterValue = model.LoadingStart.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.LoadingFinish), ParameterValue = model.LoadingFinish.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.Remark), ParameterValue = model.Remark! },
                    new Parameter { ParameterName = nameof(model.GeneralCargoList), ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList) },
                    new Parameter { ParameterName = nameof(model.BulkList), ParameterValue = JsonConvert.SerializeObject(model.BulkList) },
                    new Parameter { ParameterName = nameof(model.ContainerList), ParameterValue = JsonConvert.SerializeObject(model.ContainerList) }
                }).Build();

            var response = await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);
            return response;
        }

        public async Task<Response<DeliveryResponseDto>> SendDelivery(DeliveryRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.Deliveries)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = nameof(model.LoadingPermitId), ParameterValue = model.LoadingPermitId },
                    new Parameter { ParameterName = nameof(model.TerminalCode), ParameterValue = model.TerminalCode },
                    new Parameter { ParameterName = nameof(model.Date), ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.VehicleTypeId), ParameterValue = model.VehicleTypeId },
                    new Parameter { ParameterName = nameof(model.VehicleNo), ParameterValue = model.VehicleNo },
                    new Parameter { ParameterName = nameof(model.LoadingStart), ParameterValue = model.LoadingStart.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.LoadingFinish), ParameterValue = model.LoadingFinish.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.Remark), ParameterValue = model.Remark! },
                    new Parameter { ParameterName = nameof(model.StorageAreaCode), ParameterValue = model.StorageAreaCode },
                    new Parameter { ParameterName = nameof(model.FirstPortDischargeDate), ParameterValue = model.FirstPortDischargeDate.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.FirstTerminalDischargeDate), ParameterValue = model.FirstTerminalDischargeDate.ToString("yyyy-MM-ddTHH:mm:ss") },
                    new Parameter { ParameterName = nameof(model.GeneralCargoList), ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList) },
                    new Parameter { ParameterName = nameof(model.BulkList), ParameterValue = JsonConvert.SerializeObject(model.BulkList) },
                    new Parameter { ParameterName = nameof(model.ContainerList), ParameterValue = JsonConvert.SerializeObject(model.ContainerList) }
                }).Build();

            var response = await _requestExecutor.PostAsync<DeliveryResponseDto>(request, model.TerminalCode);
            return response;
        }

        public async Task<Response<Guid>> SendVesselDischargeRevision(VesselDischargeRevisionRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.VesselDischargesRevise)
                .WithParameters(new List<Parameter>
                {
                    new Parameter { ParameterName = "id", ParameterValue = model.Id },
                    new Parameter { ParameterName = "date", ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss.fffK", System.Globalization.CultureInfo.InvariantCulture) },
                    new Parameter { ParameterName = "voyageNoticeNo", ParameterValue = model.VoyageNoticeNo },
                    new Parameter { ParameterName = "terminalCode", ParameterValue = model.TerminalCode },
                    new Parameter { ParameterName = "billOfLadingId", ParameterValue = model.BillOfLadingId },
                    new Parameter { ParameterName = "tallyMan", ParameterValue = model.TallyMan },
                    new Parameter { ParameterName = "carrierIdNumber", ParameterValue = model.CarrierIdNumber },
                    new Parameter { ParameterName = "carrierType", ParameterValue = model.CarrierType },
                    new Parameter { ParameterName = "carrierEmptyWeight", ParameterValue = model.CarrierEmptyWeight },
                    new Parameter { ParameterName = "carrierFullWeight", ParameterValue = model.CarrierFullWeight },
                    new Parameter { ParameterName = "gateInDateTime", ParameterValue = model.GateInDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffK", System.Globalization.CultureInfo.InvariantCulture) },
                    new Parameter { ParameterName = "gateOutDateTime", ParameterValue = model.GateOutDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffK", System.Globalization.CultureInfo.InvariantCulture) },
                    new Parameter { ParameterName = "isFullyDischargedNoticed", ParameterValue = model.IsFullyDischargedNoticed },
                    new Parameter { ParameterName = "Remark", ParameterValue = model.Remark },
                    new Parameter { ParameterName = "ContainerList", ParameterValue = JsonConvert.SerializeObject(model.ContainerList) },
                    new Parameter { ParameterName = "GeneralCargoList", ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList) },
                    new Parameter { ParameterName = "BulkList", ParameterValue = JsonConvert.SerializeObject(model.BulkList) }
                }).Build();

            return await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);
        }

        public async Task<Response<Guid>> SendVesselDischarge(VesselDischargeRequestDto model)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.VesselDischarges)
                .WithParameters(new List<Parameter>
                {
                new Parameter{ParameterName = nameof(model.Date), ParameterValue = model.Date.ToString("yyyy-MM-ddTHH:mm:ss") },
                new Parameter{ParameterName = nameof(model.VoyageNoticeNo), ParameterValue = model.VoyageNoticeNo  },
                new Parameter{ParameterName = nameof(model.TerminalCode ), ParameterValue = model.TerminalCode  },
                new Parameter{ParameterName = nameof(model.BillOfLadingId), ParameterValue = model.BillOfLadingId },
                new Parameter{ParameterName = nameof(model.TallyMan), ParameterValue = model.TallyMan },
                new Parameter{ParameterName = nameof(model.CarrierIdNumber), ParameterValue = model.CarrierIdNumber },
                new Parameter{ParameterName = nameof(model.CarrierType), ParameterValue = model.CarrierType },
                new Parameter{ParameterName = nameof(model.CarrierEmptyWeight), ParameterValue = model.CarrierEmptyWeight },
                new Parameter{ParameterName = nameof(model.CarrierFullWeight), ParameterValue = model.CarrierFullWeight },
                new Parameter{ParameterName =nameof(model.GateInDateTime),ParameterValue = model.GateInDateTime.ToString("yyyy-MM-ddTHH:mm:ss") },
                new Parameter{ParameterName =nameof(model.GateOutDateTime),ParameterValue = model.GateOutDateTime.ToString("yyyy-MM-ddTHH:mm:ss") },
                new Parameter{ParameterName = nameof(model.IsFullyDischargedNoticed), ParameterValue = model.IsFullyDischargedNoticed },
                new Parameter{ParameterName = nameof(model.Remark), ParameterValue = model.Remark! },
                new Parameter{ParameterName =nameof(model.GeneralCargoList),
                    ParameterValue = JsonConvert.SerializeObject(model.GeneralCargoList.Select( s=>
                                new {
                s.HsCode,
                s.Description,
                s.BrandName,
                s.PackageTypeCode ,
                s.PackageType,
                s.PackageQuantity ,
                s.GrossWeight  ,
                s.NetWeight,
                s.IsNonPalletized ,
                s.IsDamaged,
                s.IsDangerous,
                s.Width,
                s.Height,
                s.Length,
                s.IsVoluminous,
                s.Remark,
                s.DangerousSpecification
                                }
                                ))},
                new Parameter { ParameterName =nameof(model.BulkList),
                    ParameterValue = JsonConvert.SerializeObject( model.BulkList.Select( s=>
                                new {
                s.HsCode,
                s.Description,
                s.Weight,
                s.Volume,
                s.IsDangerous,
                s.DangerousNotNoticed,
                s.DangerousSpecification,
                s.Remark,
                                }
                                ))},
                new Parameter { ParameterName =nameof(model.ContainerList),
                    ParameterValue = JsonConvert.SerializeObject(model.ContainerList.Select( s=>
                               new {
                s.ContainerNo,
                s.ContainerTypeAndSizeCode,
                s.SealNumber,
                s.Remark,
                s.IsDangerous,
                s.DangerousNotNoticed,
                s.DangerousSpecification,
                s.DischargeSpecification
                                }
                                ))}
                }).Build();

            var response = await _requestExecutor.PostAsync<Guid>(request, model.TerminalCode);

            return response;
        }

        public async Task<Response<IEnumerable<VesselLoadingPermitResponseDto>>> GetVesselLoadingPermits(PmoDateRangeWithInboxDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.Permits)
                .WithParameters(new List<Parameter>
                {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },
                new Parameter{ ParameterName = nameof(dto.InMyInbox), ParameterValue = dto.InMyInbox },

                }).Build();


            var response = await _requestExecutor.PostAsync<IEnumerable<VesselLoadingPermitResponseDto>>(request, dto.TerminalCode);

            return response;

        }

        public async Task<Response<IEnumerable<VesselLoadingListResponseDto>>> GetVesselLoadingLists(PmoDateRangeDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.VesselLoadingList)
                .WithParameters(new List<Parameter>
                {
                    new() { ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode },
                    new() { ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                    new() { ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },
                    new() { ParameterName = nameof(dto.PortCode), ParameterValue = dto.PortCode }
                })
                .Build();

            return await _requestExecutor.PostAsync<IEnumerable<VesselLoadingListResponseDto>>(
                request,
                dto.TerminalCode);
        }

        public async Task<Response<IEnumerable<LoadingPermitResponseDto>>> GetLoadingPermits(PmoDateRangeWithPagingDto dto)
        {
            var request = new PmoRequestBuilder()
                .WithCredential(_userName, _password)
                .WithService(_serviceNames.Permits)
                .WithParameters(new List<Parameter>
                {
                new Parameter{ ParameterName = nameof(dto.TerminalCode), ParameterValue = dto.TerminalCode},
                new Parameter{ ParameterName = nameof(dto.FromDate), ParameterValue = dto.FromDate },
                new Parameter{ ParameterName = nameof(dto.ToDate), ParameterValue = dto.ToDate },
                new Parameter{ ParameterName = nameof(dto.PageIndex), ParameterValue = dto.PageIndex },
                new Parameter{ ParameterName = nameof(dto.PageSize), ParameterValue = dto.PageSize },

                }).Build();


            var response = await _requestExecutor.PostAsync<GetDataWithPagingDto<LoadingPermitResponseDto>>(request, dto.TerminalCode);

            var finalResult = new Response<IEnumerable<LoadingPermitResponseDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Errors = response.Errors,
                Data = response.Data.Items
            };

            return finalResult;

        }

        public async Task<Response<bool>> ConfirmLoadingPermit(LoadingPermitConfirmationRequestDto dto)
        {
            var request = new PmoRequestBuilder()
          .WithCredential(_userName, _password)
          .WithService(_serviceNames.LoadingPermitConfirmation)
          .WithParameters(new List<Parameter>
          {
                new Parameter {ParameterName = nameof(dto.TerminalCode),ParameterValue = dto.TerminalCode },
                new Parameter {ParameterName = nameof(dto.PermitId),ParameterValue= dto.PermitId },
                new Parameter {ParameterName = nameof(dto.IsApproved),ParameterValue= dto.IsApproved },
                new Parameter {ParameterName = nameof(dto.Description),ParameterValue= dto.Description }
              }).Build();
            var response = await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
            return response;
        }

        public async Task<Response<bool>> ConfirmVesselLoadingPermit(VesselLoadingPermitConfirmationRequestDto dto)
        {
            var request = new PmoRequestBuilder()
          .WithCredential(_userName, _password)
          .WithService(_serviceNames.VesselLoadingPermitConfirmation)
          .WithParameters(new List<Parameter>
          {
                new Parameter {ParameterName = nameof(dto.TerminalCode),ParameterValue = dto.TerminalCode },
                new Parameter {ParameterName = nameof(dto.Id),ParameterValue= dto.Id },
                new Parameter {ParameterName = nameof(dto.IsApproved),ParameterValue= dto.IsApproved },
                new Parameter {ParameterName = nameof(dto.Remark),ParameterValue= dto.Remark}
              }).Build();
            var response = await _requestExecutor.PostAsync<bool>(request, dto.TerminalCode);
            return response;
        }
    }
}
