import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, finalize, tap } from 'rxjs';
import { API_BASE_URL } from '../constants/api.constants';
import { LoginRequest, RegisterRequest, Session } from '../models/auth.model';
import { SessionService } from './session.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly session = inject(SessionService);
  private readonly baseUrl = `${API_BASE_URL}/auth`;

  login(credentials: LoginRequest): Observable<Session> {
    return this.http
      .post<Session>(`${this.baseUrl}/login`, credentials)
      .pipe(tap(({ username, role }) => this.session.start({ username, role })));
  }

  register(request: RegisterRequest): Observable<Session> {
    return this.http.post<Session>(`${this.baseUrl}/register`, request);
  }

  logout(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/logout`, null).pipe(finalize(() => this.session.clear()));
  }
}
