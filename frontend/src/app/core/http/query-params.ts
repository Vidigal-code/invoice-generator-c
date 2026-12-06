import { HttpParams } from '@angular/common/http';

type QueryValue = string | number | null | undefined;

/** Monta a query string ignorando filtros vazios. */
export function toHttpParams(query: Record<string, QueryValue>): HttpParams {
  let params = new HttpParams();
  for (const [key, value] of Object.entries(query)) {
    if (value !== null && value !== undefined && value !== '') {
      params = params.set(key, value);
    }
  }
  return params;
}
