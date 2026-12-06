import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { APP_DISPLAY_NAME } from '../../../../core/constants/app-branding.constants';
import { ThemeService } from '../../../../core/services/theme.service';

/** Barra de navegação das páginas públicas (início, login e cadastro). */
@Component({
  selector: 'app-navbar',
  imports: [RouterLink, MatButtonModule, MatIconModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent {
  private readonly theme = inject(ThemeService);

  readonly appTitle = APP_DISPLAY_NAME;
  readonly isDarkMode = this.theme.isDarkMode;
  readonly menuOpen = signal(false);

  toggleTheme(): void {
    this.theme.toggleTheme();
  }

  toggleMenu(): void {
    this.menuOpen.update(open => !open);
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }
}
