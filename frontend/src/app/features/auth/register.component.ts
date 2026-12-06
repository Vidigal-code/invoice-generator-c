import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { apiErrorMessage } from '../../core/http/api-error-message';
import { AuthService } from '../../core/services/auth.service';
import { STRONG_PASSWORD_HINT, strongPasswordValidator } from '../../core/validation/password-strength.validator';
import { FooterComponent } from '../../shared/components/ui/footer/footer.component';
import { NavbarComponent } from '../../shared/components/ui/navbar/navbar.component';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink, NavbarComponent, FooterComponent],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly passwordHint = STRONG_PASSWORD_HINT;
  readonly form = inject(NonNullableFormBuilder).group({
    username: ['', [Validators.required, Validators.minLength(3), Validators.pattern(/^[a-zA-Z0-9._-]+$/)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, strongPasswordValidator]]
  });
  readonly loading = signal(false);
  readonly errorMessage = signal('');

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.auth.register(this.form.getRawValue()).subscribe({
      next: () => void this.router.navigate(['/login']),
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(apiErrorMessage(error, 'Não foi possível concluir o cadastro.'));
      }
    });
  }
}
