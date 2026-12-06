import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';

export interface DialogPopupData {
  title: string;
  message: string;
  icon: string;
  confirmLabel: string;
  cancelLabel?: string;
}

@Component({
  selector: 'app-dialog-popup',
  imports: [MatDialogModule, MatButtonModule, MatIconModule],
  templateUrl: './dialog-popup.component.html',
  styleUrl: './dialog-popup.component.scss'
})
export class DialogPopupComponent {
  readonly data = inject<DialogPopupData>(MAT_DIALOG_DATA);
}
