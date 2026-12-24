import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { ApiService } from '../../../core/services/api.service';

@Injectable()
export class VoyageCompletionService {
  constructor(private apiService: ApiService) { }

  getVoyageLookup(search: string = ''): Observable<any> {
    const params: any = { pageNumber: 1, pageSize: 20 };
    const searchTerm = search.trim();
    if (searchTerm) params.search = searchTerm;

    return this.apiService.get(`${ApiEndpoints.TDM_Voyages}/lookup`, params);
  }

  sendLoadingCompletion(voyageId: string, terminalCode: string): Observable<any> {
    return this.apiService.post(
      `${ApiEndpoints.TDM_Voyages}/send-voyage-loading-completion`,
      { voyageId, terminalCode });
  }

  sendDischargingCompletion(voyageId: string, terminalCode: string): Observable<any> {
    return this.apiService.post(
      `${ApiEndpoints.TDM_Voyages}/send-voyage-discharging-completion`,
      { voyageId, terminalCode });
  }
}
