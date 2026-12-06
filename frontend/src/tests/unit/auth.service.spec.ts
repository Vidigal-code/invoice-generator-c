import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Session } from '../../app/core/models/auth.model';
import { AuthService } from '../../app/core/services/auth.service';
import { SessionService } from '../../app/core/services/session.service';

describe('AuthService', () => {
  const admin: Session = { id: 'u1', username: 'admin', email: 'admin@example.com', role: 'Admin' };

  let auth: AuthService;
  let session: SessionService;
  let backend: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    auth = TestBed.inject(AuthService);
    session = TestBed.inject(SessionService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    backend.verify();
    localStorage.clear();
  });

  it('login posts the credentials and starts the session with username and role', () => {
    auth.login({ email: 'admin@example.com', password: 'Senha@123' }).subscribe();

    const request = backend.expectOne('/api/auth/login');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ email: 'admin@example.com', password: 'Senha@123' });
    expect(request.request.headers.has('Authorization')).toBeFalse();
    request.flush(admin);

    expect(session.user()).toEqual({ username: 'admin', role: 'Admin' });
    expect(session.isAdmin()).toBeTrue();
  });

  it('a rejected login leaves the session closed', () => {
    auth.login({ email: 'admin@example.com', password: 'errada' }).subscribe({ error: () => undefined });

    backend.expectOne('/api/auth/login').flush({ detail: 'Credenciais inválidas.' }, { status: 401, statusText: 'Unauthorized' });

    expect(session.isAuthenticated()).toBeFalse();
  });

  it('register creates the user without opening a session', () => {
    auth.register({ username: 'ana', email: 'ana@example.com', password: 'Senha@123' }).subscribe();

    const request = backend.expectOne('/api/auth/register');
    expect(request.request.method).toBe('POST');
    request.flush({ ...admin, username: 'ana', role: 'User' }, { status: 201, statusText: 'Created' });

    expect(session.isAuthenticated()).toBeFalse();
  });

  it('logout ends the server session and clears the local state', () => {
    session.start({ username: 'admin', role: 'Admin' });

    auth.logout().subscribe();

    const request = backend.expectOne('/api/auth/logout');
    expect(request.request.method).toBe('POST');
    request.flush(null, { status: 204, statusText: 'No Content' });

    expect(session.isAuthenticated()).toBeFalse();
    expect(localStorage.getItem('role')).toBeNull();
  });

  it('logout clears the local state even when the request fails', () => {
    session.start({ username: 'admin', role: 'Admin' });

    auth.logout().subscribe({ error: () => undefined });
    backend.expectOne('/api/auth/logout').error(new ProgressEvent('error'));

    expect(session.isAuthenticated()).toBeFalse();
  });

  it('restores the display state after a reload', () => {
    session.start({ username: 'ana', role: 'User' });

    const reloaded = TestBed.runInInjectionContext(() => new SessionService());

    expect(reloaded.user()).toEqual({ username: 'ana', role: 'User' });
    expect(reloaded.isAdmin()).toBeFalse();
  });
});
