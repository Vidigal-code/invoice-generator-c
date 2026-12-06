import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, effect, inject, input, signal, untracked } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Subscription } from 'rxjs';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { AgreementsService } from '../../../core/services/agreements.service';

interface LoadedPdf {
  url: string;
  frameUrl: SafeResourceUrl;
}

/** Exibe o boleto em PDF emitido pela API, com opções de baixar e abrir em nova aba. */
@Component({
  selector: 'app-billet-viewer',
  imports: [MatProgressSpinnerModule, MatButtonModule, MatIconModule],
  templateUrl: './billet-viewer.component.html',
  styleUrl: './billet-viewer.component.scss'
})
export class BilletViewerComponent {
  private readonly agreements = inject(AgreementsService);
  private readonly sanitizer = inject(DomSanitizer);
  private request?: Subscription;

  readonly billetId = input.required<number>();

  readonly pdf = signal<LoadedPdf | null>(null);
  readonly loading = signal(false);
  readonly errorMessage = signal('');

  constructor() {
    effect(() => {
      const billetId = this.billetId();
      untracked(() => this.load(billetId));
    });
    inject(DestroyRef).onDestroy(() => this.release());
  }

  load(billetId: number): void {
    this.release();
    this.loading.set(true);
    this.errorMessage.set('');

    this.request = this.agreements.getBilletPdf(billetId).subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        // A URL é criada aqui, a partir do PDF devolvido pela própria API: não contém entrada do usuário.
        const frameUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url); // NOSONAR
        this.pdf.set({ url, frameUrl });
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(apiErrorMessage(error, 'Não foi possível carregar o boleto. Tente novamente.'));
        this.loading.set(false);
      }
    });
  }

  private release(): void {
    this.request?.unsubscribe();
    const loaded = this.pdf();
    if (loaded) {
      URL.revokeObjectURL(loaded.url);
      this.pdf.set(null);
    }
  }
}
