import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { ApiService } from '../../../core/services/api.service';
import {
  CreateStoreExitDocumentRequest,
  StoreExitDocumentFilters,
  ValidateStoreExitDocumentRequest
} from '../models/store-exit-document.model';

@Injectable({ providedIn: 'root' })
export class StoreExitDocumentService {
  constructor(private apiService: ApiService) { }

  getStoreReceipts(search = '', pageNumber = 1, pageSize = 20): Observable<any> {
    const params: Record<string, string | number> = { pageNumber, pageSize };
    const searchTerm = search.trim();
    if (searchTerm) params['search'] = searchTerm;
    return this.apiService.get(`${ApiEndpoints.Store_Exit_Documents}/store-receipts`, params);
  }

  getApprovedVesselLoadingPermits(storeReceiptIpasId: string): Observable<any> {
    return this.apiService.get(
      `${ApiEndpoints.VesselLoadingPermit}/approved/by-store-receipt/${storeReceiptIpasId}`);
  }

  getApprovedLoadingPermits(storeReceiptIpasId: string): Observable<any> {
    return this.apiService.get(
      `${ApiEndpoints.LoadingPermit}/approved/by-store-receipt/${storeReceiptIpasId}`);
  }

  getPaged(pageNumber = 1, pageSize = 10, filters?: StoreExitDocumentFilters): Observable<any> {
    const params: Record<string, string | number> = { pageNumber, pageSize };
    const search = filters?.search?.trim();
    if (search) params['search'] = search;
    if (filters?.dateFrom) params['dateFrom'] = this.formatDate(filters.dateFrom);
    if (filters?.dateTo) params['dateTo'] = this.formatDate(filters.dateTo);
    if (filters?.storeReceiptId) params['storeReceiptId'] = filters.storeReceiptId;
    if (filters?.stateId) params['stateId'] = filters.stateId;
    return this.apiService.get(ApiEndpoints.Store_Exit_Documents, params);
  }

  getById(id: string): Observable<any> {
    return this.apiService.get(`${ApiEndpoints.Store_Exit_Documents}/${id}`);
  }

  getDischargeParents(id: string): Observable<any> {
    return this.apiService.get(`${ApiEndpoints.Store_Exit_Documents}/${id}/discharge-parents`);
  }

  create(request: CreateStoreExitDocumentRequest): Observable<any> {
    return this.apiService.post(ApiEndpoints.Store_Exit_Documents, request);
  }

  validate(id: string, request: ValidateStoreExitDocumentRequest): Observable<any> {
    return this.apiService.post(`${ApiEndpoints.Store_Exit_Documents}/${id}/validate`, request);
  }

  cancel(id: string): Observable<any> {
    return this.apiService.post(`${ApiEndpoints.Store_Exit_Documents}/${id}/cancel`, {});
  }

  sendToIpas(id: string): Observable<any> {
    return this.apiService.post(`${ApiEndpoints.Store_Exit_Documents}/${id}/send-land-exit-delivery-to-ipas`, {});
  }

  private formatDate(date: Date): string {
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }
}
