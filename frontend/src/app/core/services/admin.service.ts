import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../constants/api.constants';
import { toHttpParams } from '../http/query-params';
import { AuditLog, AuditLogFilter, UpdateUserRequest, User } from '../models/admin.model';
import { PageRequest, PagedResponse } from '../models/paging.model';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/admin`;

  listUsers(search: string, page: PageRequest): Observable<PagedResponse<User>> {
    return this.http.get<PagedResponse<User>>(`${this.baseUrl}/users`, {
      params: toHttpParams({ search, ...page })
    });
  }

  updateUser(userId: string, request: UpdateUserRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/users/${userId}`, request);
  }

  resetPassword(userId: string, newPassword: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/users/${userId}/reset-password`, { newPassword });
  }

  listAuditLogs(filter: AuditLogFilter, page: PageRequest): Observable<PagedResponse<AuditLog>> {
    return this.http.get<PagedResponse<AuditLog>>(`${this.baseUrl}/audit-logs`, {
      params: toHttpParams({ ...filter, ...page })
    });
  }
}
