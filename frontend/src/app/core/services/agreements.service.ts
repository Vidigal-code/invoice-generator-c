import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../constants/api.constants';
import { toHttpParams } from '../http/query-params';
import {
  Agreement,
  AgreementRequest,
  AgreementSimulation,
  AgreementSimulationRequest,
  AgreementSummary
} from '../models/agreement.model';
import { PageRequest, PagedResponse } from '../models/paging.model';

@Injectable({ providedIn: 'root' })
export class AgreementsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/agreements`;

  simulate(request: AgreementSimulationRequest): Observable<AgreementSimulation> {
    return this.http.post<AgreementSimulation>(`${this.baseUrl}/simulation`, request);
  }

  create(request: AgreementRequest): Observable<Agreement> {
    return this.http.post<Agreement>(this.baseUrl, request);
  }

  list(page: PageRequest): Observable<PagedResponse<AgreementSummary>> {
    return this.http.get<PagedResponse<AgreementSummary>>(this.baseUrl, { params: toHttpParams({ ...page }) });
  }

  get(agreementId: string): Observable<Agreement> {
    return this.http.get<Agreement>(`${this.baseUrl}/${agreementId}`);
  }

  getBilletPdf(billetId: number): Observable<Blob> {
    return this.http.get(`${API_BASE_URL}/billets/${billetId}/pdf`, { responseType: 'blob' });
  }
}
