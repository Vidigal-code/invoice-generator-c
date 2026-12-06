import { PtBrPaginatorIntl } from '../../app/core/i18n/pt-br-paginator-intl';

describe('PtBrPaginatorIntl', () => {
  const intl = new PtBrPaginatorIntl();

  it('describes the visible range in Portuguese', () => {
    expect(intl.getRangeLabel(0, 20, 45)).toBe('1 – 20 de 45');
    expect(intl.getRangeLabel(2, 20, 45)).toBe('41 – 45 de 45');
  });

  it('describes an empty list', () => {
    expect(intl.getRangeLabel(0, 20, 0)).toBe('0 de 0');
  });
});
