
import { Injectable, inject, signal, DOCUMENT } from '@angular/core';

const THEME_KEY = 'theme';
const DARK_CLASS = 'dark-theme';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly document = inject(DOCUMENT);

  readonly isDarkMode = signal(localStorage.getItem(THEME_KEY) !== 'light');

  applyStoredTheme(): void {
    this.document.body.classList.toggle(DARK_CLASS, this.isDarkMode());
  }

  toggleTheme(): void {
    this.isDarkMode.update(dark => !dark);
    localStorage.setItem(THEME_KEY, this.isDarkMode() ? 'dark' : 'light');
    this.applyStoredTheme();
  }
}
