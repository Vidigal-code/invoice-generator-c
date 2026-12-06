import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { SessionService } from '../../app/core/services/session.service';
import { LoginComponent } from '../../app/features/auth/login.component';

describe('LoginComponent', () => {
  let fixture: ComponentFixture<LoginComponent>;
  let page: HTMLElement;
  let backend: HttpTestingController;
  let navigate: jasmine.Spy;

  beforeEach(async () => {
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    }).compileComponents();

    backend = TestBed.inject(HttpTestingController);
    navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);
    fixture = TestBed.createComponent(LoginComponent);
    page = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
  });

  afterEach(() => {
    backend.verify();
    localStorage.clear();
  });

  function type(selector: string, value: string): void {
    const input = page.querySelector<HTMLInputElement>(selector)!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  function submit(email: string, password: string): void {
    type('input[formControlName="email"]', email);
    type('input[formControlName="password"]', password);
    fixture.detectChanges();
    page.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    fixture.detectChanges();
  }

  it('keeps the submit button disabled until both fields are filled', () => {
    expect(page.querySelector<HTMLButtonElement>('button[type="submit"]')!.disabled).toBeTrue();
  });

  it('opens the session and goes to the dashboard on success', () => {
    submit('admin', 'Senha@123');

    backend
      .expectOne('/api/auth/login')
      .flush({ id: 'u1', username: 'admin', email: 'admin@example.com', role: 'Admin' });

    expect(TestBed.inject(SessionService).user()).toEqual({ username: 'admin', role: 'Admin' });
    expect(navigate).toHaveBeenCalledOnceWith(['/dashboard']);
  });

  it('shows the message returned by the API when the credentials are rejected', () => {
    submit('admin', 'errada');

    backend
      .expectOne('/api/auth/login')
      .flush({ title: 'Unauthorized', detail: 'Credenciais inválidas.' }, { status: 401, statusText: 'Unauthorized' });
    fixture.detectChanges();

    expect(page.querySelector('[role="alert"]')?.textContent).toContain('Credenciais inválidas.');
    expect(navigate).not.toHaveBeenCalled();
  });
});
