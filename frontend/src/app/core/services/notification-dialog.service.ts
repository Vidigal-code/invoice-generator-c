import { Injectable, inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Observable, map } from 'rxjs';
import { DialogPopupComponent, DialogPopupData } from '../../shared/components/ui/dialog-popup.component';

@Injectable({ providedIn: 'root' })
export class NotificationDialogService {
  private readonly dialog = inject(MatDialog);

  showSuccess(message: string, title = 'Sucesso'): void {
    this.open({ title, message, icon: 'check_circle', confirmLabel: 'OK' });
  }

  showError(title: string, message: string): void {
    this.open({ title, message, icon: 'error_outline', confirmLabel: 'Fechar' });
  }

  confirm(title: string, message: string, confirmLabel: string): Observable<boolean> {
    return this.open({ title, message, icon: 'warning', confirmLabel, cancelLabel: 'Voltar' })
      .afterClosed()
      .pipe(map(confirmed => confirmed === true));
  }

  private open(data: DialogPopupData) {
    return this.dialog.open<DialogPopupComponent, DialogPopupData, boolean>(DialogPopupComponent, {
      width: '420px',
      maxWidth: '92vw',
      data
    });
  }
}
