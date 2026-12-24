export interface TallyQuantityVariance {
  id: string;
  voyageId: string;
  voyageNoticeNo: string;
  berth: string;
  vessel: string;
  voyageShippingLineId: string;
  voyageShippingLine: string;
  shippingAgent: string;
  shippingAgentIdNumber: string;
  isApproved: boolean;
  approvedAt?: string | null;
  isApprovedByAgent: boolean;
  isApprovedByOperator: boolean;
  billOfLadings: TallyQuantityVarianceBillOfLading[];
  approvers: TallyQuantityVarianceApprover[];
}

export interface TallyQuantityVarianceBillOfLading {
  id: string;
  no: string;
  consignee: string;
  consignor: string;
  packageQuantity: number;
  overage: number;
  shortage: number;
  containerList: TallyQuantityVarianceContainer[];
  generalCargoList: TallyQuantityVarianceGeneralCargo[];
  bulkList: TallyQuantityVarianceBulk[];
}

export interface TallyQuantityVarianceContainer {
  no: string;
  isoCode: string;
  sealNumber: string;
  varianceTypeName: string;
  billOfLadingAmount: number;
  dischargeAmount: number;
  overageAmount: number;
  shortageAmount: number;
}

export interface TallyQuantityVarianceGeneralCargo {
  id: string;
  description: string;
  hsCode: string;
  packageType: string;
  packageQuantity: number;
  grossWeight: number;
  netWeight: number;
  varianceTypeName: string;
  billOfLadingAmount: number;
  dischargeAmount: number;
  overageAmount: number;
  shortageAmount: number;
}

export interface TallyQuantityVarianceBulk {
  id: string;
  hsCode: string;
  description: string;
  weight: number;
  isDangerous: boolean;
  varianceTypeName: string;
  billOfLadingAmount: number;
  dischargeAmount: number;
  overageAmount: number;
  shortageAmount: number;
}

export interface TallyQuantityVarianceApprover {
  id: string;
  shippingAgent: string;
  terminal: string;
  approveBy: string;
  approveDate: string;
}
