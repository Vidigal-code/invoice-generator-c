import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { unauthorizedInterceptor } from '../../app/core/interceptors/unauthorized.interceptor';
import { SessionService } from '../../app/core/services/session.service';

describe('unauthorizedInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  let session: SessionService;
  let navigate: jasmine.Spy;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([unauthorizedInterceptor])),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
    session = TestBed.inject(SessionService);
    navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);
    session.start({ username: 'ana', role: 'User' });
  });

  afterEach(() => {
    backend.verify();
    localStorage.clear();
  });

  function respond(url: string, status: number): jasmine.Spy {
    const onError = jasmine.createSpy('onError');
    http.get(url).subscribe({ error: onError });
    backend.expectOne(url).flush({ detail: 'erro' }, { status, statusText: 'Error' });
    return onError;
  }

  it('clears the session and goes to the login page on 401, without surfacing an error', () => {
    const onError = respond('/api/contracts', 401);

    expect(session.isAuthenticated()).toBeFalse();
    expect(navigate).toHaveBeenCalledOnceWith(['/login']);
    expect(onError).not.toHaveBeenCalled();
  });

  it('keeps the session when the login request itself is rejected', () => {
    const onError = jasmine.createSpy('onError');
    http.post('/api/auth/login', {}).subscribe({ error: onError });
    backend.expectOne('/api/auth/login').flush({ detail: 'Credenciais inválidas.' }, { status: 401, statusText: 'Unauthorized' });

    expect(session.isAuthenticated()).toBeTrue();
    expect(navigate).not.toHaveBeenCalled();
    expect(onError).toHaveBeenCalled();
  });

  it('keeps the session on other errors', () => {
    respond('/api/contracts', 403);
    respond('/api/agreements', 500);

    expect(session.isAuthenticated()).toBeTrue();
    expect(navigate).not.toHaveBeenCalled();
  });
});
