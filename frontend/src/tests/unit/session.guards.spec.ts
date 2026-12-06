import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, CanActivateFn, Router, RouterStateSnapshot, UrlTree, provideRouter } from '@angular/router';
import { adminGuard, authGuard, guestGuard } from '../../app/core/guards/session.guards';
import { UserRole } from '../../app/core/models/auth.model';
import { SessionService } from '../../app/core/services/session.service';

describe('session guards', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  afterEach(() => localStorage.clear());

  function signIn(role: UserRole): void {
    TestBed.inject(SessionService).start({ username: 'ana', role });
  }

  /** Devolve `true` quando a rota é liberada ou a URL para onde o guard redireciona. */
  function run(guard: CanActivateFn): true | string {
    const result = TestBed.runInInjectionContext(() =>
      guard(new ActivatedRouteSnapshot(), { url: '/' } as RouterStateSnapshot)
    );
    return result instanceof UrlTree ? TestBed.inject(Router).serializeUrl(result) : (result as true);
  }

  it('authGuard sends anonymous visitors to the login page', () => {
    expect(run(authGuard)).toBe('/login');
  });

  it('authGuard lets signed-in users through', () => {
    signIn('User');
    expect(run(authGuard)).toBeTrue();
  });

  it('adminGuard sends non-admin users back to the dashboard', () => {
    signIn('User');
    expect(run(adminGuard)).toBe('/dashboard');
  });

  it('adminGuard lets administrators through', () => {
    signIn('Admin');
    expect(run(adminGuard)).toBeTrue();
  });

  it('guestGuard lets anonymous visitors through', () => {
    expect(run(guestGuard)).toBeTrue();
  });

  it('guestGuard sends signed-in users to the dashboard', () => {
    signIn('User');
    expect(run(guestGuard)).toBe('/dashboard');
  });
});
