export interface StoreExitReceiptOption {
  id: string;
  ipasStoreReceiptId: string;
  ipasStoreReceiptNo: string;
  arrivalTypeCode: string;
  arrivalTypeName?: string;
  consigneeName?: string;
  storeNames?: string;
  cargoTypeName?: string;
  ipasDeclarationNo?: string;
  voyageNoticeNo?: string;
}

export interface ApprovedLoadingPermitOption {
  id: string;
  serialNo?: string | number;
  ownerName?: string;
  ownerRepName?: string;
  expirationDate?: string | Date | null;
}

export interface CreateStoreExitDocumentRequest {
  storeReceiptId: string;
  vehicleNumber: string;
  loadingPermitId: string;
  date: Date;
}

export interface ValidateStoreExitDocumentRequest {
  packNb: number;
  weight: number;
  parentOperationId?: string;
}

export interface StoreExitDischargeParentOption {
  id: string;
  storeName?: string | null;
  containerNo?: string | null;
  commodityName?: string | null;
  date: string | Date;
  remainingPackNb: number;
  remainingWeight: number;
  unitWeight: number;
}

export interface StoreExitDocument {
  id: string;
  serial: string;
  vehicleNumber: string;
  issueDate: string | Date;
  loadingPermitId?: string | null;
  storeReceiptId?: string | null;
  ipasStoreReceiptNo?: string | null;
  storeNames?: string | null;
  arrivalTypeCode?: string | null;
  arrivalTypeName?: string | null;
  cargoTypeId?: string | null;
  cargoTypeName?: string | null;
  stateCode: 'Issued' | 'Validated' | 'Cancelled' | string;
  stateName: string;
  packNb: number;
  weight: number;
  ipasDeliveryId?: string | null;
  ipasDeliverySerialNo?: number | null;
}

export interface StoreExitDocumentFilters {
  search?: string | null;
  dateFrom?: Date | null;
  dateTo?: Date | null;
  storeReceiptId?: string | null;
  stateId?: string | null;
}
