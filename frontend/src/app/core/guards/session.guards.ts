import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from '../services/session.service';

export const authGuard: CanActivateFn = () =>
  inject(SessionService).isAuthenticated() || inject(Router).parseUrl('/login');

export const adminGuard: CanActivateFn = () =>
  inject(SessionService).isAdmin() || inject(Router).parseUrl('/dashboard');

export const guestGuard: CanActivateFn = () =>
  !inject(SessionService).isAuthenticated() || inject(Router).parseUrl('/dashboard');
