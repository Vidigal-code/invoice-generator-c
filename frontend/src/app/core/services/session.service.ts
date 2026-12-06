import { Injectable, computed, signal } from '@angular/core';
import { UserRole } from '../models/auth.model';

export interface SessionUser {
  username: string;
  role: UserRole;
}

const USERNAME_KEY = 'username';
const ROLE_KEY = 'role';

function readStoredUser(): SessionUser | null {
  const username = localStorage.getItem(USERNAME_KEY);
  const role = localStorage.getItem(ROLE_KEY);
  return username && (role === 'Admin' || role === 'User') ? { username, role } : null;
}

/** Estado de exibição da sessão. A autenticação em si fica no cookie HttpOnly do servidor. */
@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly current = signal<SessionUser | null>(readStoredUser());

  readonly user = this.current.asReadonly();
  readonly isAuthenticated = computed(() => this.current() !== null);
  readonly isAdmin = computed(() => this.current()?.role === 'Admin');

  start(user: SessionUser): void {
    localStorage.setItem(USERNAME_KEY, user.username);
    localStorage.setItem(ROLE_KEY, user.role);
    this.current.set(user);
  }

  clear(): void {
    localStorage.removeItem(USERNAME_KEY);
    localStorage.removeItem(ROLE_KEY);
    this.current.set(null);
  }
}
