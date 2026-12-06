export interface PageRequest {
  page: number;
  pageSize: number;
}

export interface PagedResponse<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export function emptyPage<T>(pageSize: number): PagedResponse<T> {
  return { items: [], total: 0, page: 1, pageSize };
}
