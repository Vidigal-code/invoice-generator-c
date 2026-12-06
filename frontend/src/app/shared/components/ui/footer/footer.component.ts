import { Component } from '@angular/core';
import { APP_DISPLAY_NAME } from '../../../../core/constants/app-branding.constants';

@Component({
  selector: 'app-footer',
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.scss'
})
export class FooterComponent {
  readonly appTitle = APP_DISPLAY_NAME;
  readonly year = new Date().getFullYear();
}
