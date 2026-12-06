import { ApplicationConfig, LOCALE_ID, inject, provideAppInitializer, provideZoneChangeDetection } from '@angular/core';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { DateAdapter, MAT_DATE_FORMATS, MAT_DATE_LOCALE } from '@angular/material/core';
import { MatPaginatorIntl } from '@angular/material/paginator';

import { routes } from './app.routes';
import { BrNativeDateAdapter } from './core/datetime/br-native-date-adapter';
import { PtBrPaginatorIntl } from './core/i18n/pt-br-paginator-intl';
import { unauthorizedInterceptor } from './core/interceptors/unauthorized.interceptor';
import { ThemeService } from './core/services/theme.service';

/** Formato pt-BR com dia/mês com zeros à esquerda no datepicker Material. */
export const ptBrMatDateFormats = {
  parse: { dateInput: 'dd/MM/yyyy' },
  display: {
    dateInput: 'dd/MM/yyyy',
    monthYearLabel: 'MMM yyyy',
    dateA11yLabel: 'dd/MM/yyyy',
    monthYearA11yLabel: 'MMMM yyyy'
  }
};

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(withFetch(), withInterceptors([unauthorizedInterceptor])),
    provideAppInitializer(() => inject(ThemeService).applyStoredTheme()),
    { provide: LOCALE_ID, useValue: 'pt-BR' },
    { provide: MAT_DATE_LOCALE, useValue: 'pt-BR' },
    { provide: MAT_DATE_FORMATS, useValue: ptBrMatDateFormats },
    { provide: DateAdapter, useClass: BrNativeDateAdapter },
    { provide: MatPaginatorIntl, useClass: PtBrPaginatorIntl }
  ]
};
