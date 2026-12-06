import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../constants/api.constants';
import { toHttpParams } from '../http/query-params';
import { AuditLog } from '../models/admin.model';
import {
  Contract,
  ContractFilter,
  CreateContractRequest,
  CreatedContract,
  UpdateContractRequest
} from '../models/contract.model';
import { Debt } from '../models/debt.model';
import { PageRequest, PagedResponse } from '../models/paging.model';

@Injectable({ providedIn: 'root' })
export class ContractsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/contracts`;

  list(filter: ContractFilter, page: PageRequest): Observable<PagedResponse<Contract>> {
    return this.http.get<PagedResponse<Contract>>(this.baseUrl, { params: toHttpParams({ ...filter, ...page }) });
  }

  getDebt(contractId: string): Observable<Debt> {
    return this.http.get<Debt>(`${this.baseUrl}/${contractId}/debt`);
  }

  getHistory(contractId: string, page: PageRequest): Observable<PagedResponse<AuditLog>> {
    return this.http.get<PagedResponse<AuditLog>>(`${this.baseUrl}/${contractId}/history`, {
      params: toHttpParams({ ...page })
    });
  }

  create(request: CreateContractRequest): Observable<CreatedContract> {
    return this.http.post<CreatedContract>(this.baseUrl, request);
  }

  update(contractId: string, request: UpdateContractRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${contractId}`, request);
  }

  cancel(contractId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${contractId}`);
  }
}
