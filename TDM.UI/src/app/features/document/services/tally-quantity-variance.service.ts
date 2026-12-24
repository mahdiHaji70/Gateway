import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { ApiService } from '../../../core/services/api.service';
import { TallyQuantityVariance } from '../models/tally-quantity-variance.model';

@Injectable()
export class TallyQuantityVarianceService {
  constructor(private apiService: ApiService) { }

  getVoyageLookup(search: string = ''): Observable<any> {
    const params: any = { pageNumber: 1, pageSize: 20 };
    const searchTerm = search.trim();
    if (searchTerm) params.search = searchTerm;
    return this.apiService.get(ApiEndpoints.TDM_Voyages, params);
  }

  getByVoyageId(voyageId: string): Observable<any> {
    return this.apiService.get(`${ApiEndpoints.Tally_Quantity_Variances}/by-voyage/${voyageId}`);
  }

  confirm(id: string, terminalCode: string): Observable<any> {
    return this.apiService.post(`${ApiEndpoints.Tally_Quantity_Variances}/confirm`, { id, terminalCode });
  }
}
