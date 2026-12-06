import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from '../models/problem-details.model';

export const GENERIC_ERROR_MESSAGE = 'Não foi possível concluir a operação. Tente novamente em instantes.';

function isProblemDetails(body: unknown): body is ProblemDetails {
  return typeof body === 'object' && body !== null && !(body instanceof Blob);
}

/** Mensagem exibível de uma falha da API: `detail`, depois o primeiro erro de validação, depois o texto padrão. */
export function apiErrorMessage(error: HttpErrorResponse, fallback = GENERIC_ERROR_MESSAGE): string {
  const problem: unknown = error.error;
  if (!isProblemDetails(problem)) {
    return fallback;
  }

  const firstValidationError = Object.values(problem.errors ?? {}).flat()[0];
  return problem.detail || firstValidationError || fallback;
}
