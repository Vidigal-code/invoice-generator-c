import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { EMPTY, catchError, throwError } from 'rxjs';
import { API_BASE_URL } from '../constants/api.constants';
import { SessionService } from '../services/session.service';

const CREDENTIAL_ENDPOINTS = [`${API_BASE_URL}/auth/login`, `${API_BASE_URL}/auth/register`];

/**
 * Sessão expirada ou inexistente: limpa o estado local e volta para o login.
 * A requisição termina sem erro, pois a tela que a originou está sendo abandonada.
 */
export const unauthorizedInterceptor: HttpInterceptorFn = (request, next) => {
  const session = inject(SessionService);
  const router = inject(Router);

  return next(request).pipe(
    catchError((error: unknown) => {
      const sessionEnded =
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        !CREDENTIAL_ENDPOINTS.includes(request.url);

      if (!sessionEnded) {
        return throwError(() => error);
      }

      session.clear();
      void router.navigate(['/login']);
      return EMPTY;
    })
  );
};
