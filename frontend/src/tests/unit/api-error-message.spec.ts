import { HttpErrorResponse } from '@angular/common/http';
import { GENERIC_ERROR_MESSAGE, apiErrorMessage } from '../../app/core/http/api-error-message';

describe('apiErrorMessage', () => {
  it('prefers the problem detail', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: { title: 'Conflict', detail: 'O contrato já possui um acordo ativo.', errors: { field: ['ignorado'] } }
    });

    expect(apiErrorMessage(error)).toBe('O contrato já possui um acordo ativo.');
  });

  it('falls back to the first validation error', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { title: 'Validation', errors: { Password: ['Senha fraca.', 'Outra.'], Email: ['E-mail inválido.'] } }
    });

    expect(apiErrorMessage(error)).toBe('Senha fraca.');
  });

  it('uses the generic message when the body carries no usable text', () => {
    expect(apiErrorMessage(new HttpErrorResponse({ status: 500, error: null }))).toBe(GENERIC_ERROR_MESSAGE);
    expect(apiErrorMessage(new HttpErrorResponse({ status: 0, error: 'falha de rede' }))).toBe(GENERIC_ERROR_MESSAGE);
    expect(apiErrorMessage(new HttpErrorResponse({ status: 404, error: new Blob(['{}']) }))).toBe(
      GENERIC_ERROR_MESSAGE
    );
  });

  it('uses the caller fallback when provided', () => {
    const error = new HttpErrorResponse({ status: 500, error: { title: 'Erro' } });

    expect(apiErrorMessage(error, 'Não foi possível carregar o boleto.')).toBe('Não foi possível carregar o boleto.');
  });
});
