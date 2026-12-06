import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideNativeDateAdapter } from '@angular/material/core';
import { Agreement, AgreementSimulation, AgreementSummary } from '../../app/core/models/agreement.model';
import { Contract } from '../../app/core/models/contract.model';
import { Debt } from '../../app/core/models/debt.model';
import { PagedResponse } from '../../app/core/models/paging.model';
import { DashboardComponent } from '../../app/features/dashboard/dashboard.component';

const CONTRACT_ID = 'c0000000-0000-0000-0000-000000000001';
const AGREEMENT_ID = 'a0000000-0000-0000-0000-000000000001';
const DIGITABLE_LINE = '99991.70008 00000.000018 00123.450001 1 10000000061200';

function page<T>(items: T[]): PagedResponse<T> {
  return { items, total: items.length, page: 1, pageSize: 10 };
}

const activeContract: Contract = {
  id: CONTRACT_ID,
  contractNumber: 'CT-2026-001',
  debtorName: 'Maria Souza',
  debtorDocument: '52998224725',
  portfolio: 'Standard',
  status: 'Active',
  originalValue: 600,
  ownerUserId: null,
  ownerUsername: null,
  createdAt: '2026-01-10T12:00:00Z'
};

const negotiatedContract: Contract = {
  ...activeContract,
  id: 'c0000000-0000-0000-0000-000000000002',
  contractNumber: 'CT-2026-002',
  status: 'Negotiated'
};

const debt: Debt = {
  contractId: CONTRACT_ID,
  contractNumber: 'CT-2026-001',
  debtorName: 'Maria Souza',
  portfolio: 'Standard',
  contractStatus: 'Active',
  referenceDate: '2026-12-06',
  rulesVersion: '2026.1',
  penaltyPercent: 2,
  monthlyInterestPercent: 1,
  principalAmount: 600,
  penaltyAmount: 12,
  interestAmount: 12,
  totalAmount: 624,
  installments: [
    {
      installmentId: 'i0000000-0000-0000-0000-000000000001',
      number: 1,
      dueDate: '2026-10-07',
      principal: 600,
      daysOverdue: 60,
      penalty: 12,
      interest: 12,
      total: 624
    }
  ],
  terms: {
    maxInstallments: 12,
    minInstallmentAmount: 50,
    minFirstDueDate: '2026-12-06',
    maxFirstDueDate: '2026-12-16',
    discountTiers: [
      { maxInstallments: 1, chargesDiscountPercent: 50 },
      { maxInstallments: 12, chargesDiscountPercent: 0 }
    ]
  }
};

const simulation: AgreementSimulation = {
  contractId: CONTRACT_ID,
  referenceDate: '2026-12-06',
  principalAmount: 600,
  penaltyAmount: 12,
  interestAmount: 12,
  chargesDiscountPercent: 50,
  discountAmount: 12,
  totalAmount: 612,
  installments: [{ number: 1, dueDate: '2026-12-06', amount: 612 }]
};

const agreement: Agreement = {
  id: AGREEMENT_ID,
  contractId: CONTRACT_ID,
  contractNumber: 'CT-2026-001',
  debtorName: 'Maria Souza',
  debtorDocument: '52998224725',
  status: 'Active',
  createdAt: '2026-12-06T15:00:00Z',
  referenceDate: '2026-12-06',
  rulesVersion: '2026.1',
  penaltyPercent: 2,
  monthlyInterestPercent: 1,
  chargesDiscountPercent: 50,
  principalAmount: 600,
  penaltyAmount: 12,
  interestAmount: 12,
  discountAmount: 12,
  totalAmount: 612,
  items: [
    { installmentNumber: 1, dueDate: '2026-10-07', principal: 600, daysOverdue: 60, penalty: 12, interest: 12, total: 624 }
  ],
  billets: [{ id: 17, number: 1, dueDate: '2026-12-06', amount: 612, status: 'Pending', digitableLine: DIGITABLE_LINE }]
};

const agreementSummary: AgreementSummary = {
  id: AGREEMENT_ID,
  contractId: CONTRACT_ID,
  contractNumber: 'CT-2026-001',
  debtorName: 'Maria Souza',
  status: 'Active',
  createdAt: '2026-12-06T15:00:00Z',
  totalAmount: 612,
  installmentsCount: 1
};

describe('DashboardComponent', () => {
  let fixture: ComponentFixture<DashboardComponent>;
  let view: HTMLElement;
  let backend: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideNativeDateAdapter()]
    }).compileComponents();

    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(DashboardComponent);
    view = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();
  });

  afterEach(() => backend.verify());

  function flushLists(contracts: Contract[], agreements: AgreementSummary[]): void {
    backend.expectOne(request => request.url === '/api/contracts').flush(page(contracts));
    backend.expectOne(request => request.url === '/api/agreements').flush(page(agreements));
    fixture.detectChanges();
  }

  function button(label: string): HTMLButtonElement {
    const match = Array.from(view.querySelectorAll('button')).find(candidate => candidate.textContent?.includes(label));
    if (!match) {
      throw new Error(`Botão "${label}" não encontrado.`);
    }
    return match;
  }

  function click(label: string): void {
    button(label).click();
    fixture.detectChanges();
  }

  function rowsOf(caption: string): string[] {
    const table = Array.from(view.querySelectorAll('table')).find(
      candidate => candidate.caption?.textContent === caption
    );
    return Array.from(table?.querySelectorAll('tbody tr') ?? []).map(row => row.textContent ?? '');
  }

  it('lists the contracts and offers the debt calculation only for active ones', () => {
    flushLists([activeContract, negotiatedContract], []);

    const rows = rowsOf('Contratos da carteira');
    expect(rows.length).toBe(2);
    expect(rows[0]).toContain('CT-2026-001');
    expect(rows[0]).toContain('Carteira padrão');
    expect(rows[0]).toContain('Ativo');
    expect(rows[0]).toContain('Calcular dívida');
    expect(rows[1]).toContain('Negociado');
    expect(rows[1]).not.toContain('Calcular dívida');
    expect(view.textContent).toContain('Nenhum acordo formalizado ainda.');
  });

  it('goes from the updated debt to the simulation and the formalized agreement with its boletos', () => {
    flushLists([activeContract], []);

    click('Calcular dívida');
    backend.expectOne(`/api/contracts/${CONTRACT_ID}/debt`).flush(debt);
    fixture.detectChanges();

    expect(view.textContent).toContain('Dívida atualizada');
    expect(view.textContent).toContain('2026.1');
    expect(view.textContent).toContain('1% a.m.');
    const memory = rowsOf('Memória de cálculo por parcela');
    expect(memory.length).toBe(1);
    expect(memory[0]).toContain('07/10/2026');
    expect(memory[0]).toContain('60');
    expect(memory[0]).toContain('624');

    click('Simular');
    const simulationRequest = backend.expectOne('/api/agreements/simulation');
    expect(simulationRequest.request.body).toEqual({
      contractId: CONTRACT_ID,
      installmentsCount: 1,
      firstDueDate: '2026-12-06'
    });
    simulationRequest.flush(simulation);
    fixture.detectChanges();

    expect(view.textContent).toContain('Total do acordo');
    expect(rowsOf('Parcelas do acordo simulado')[0]).toContain('612');

    click('Formalizar acordo');
    const formalization = backend.expectOne(
      request => request.method === 'POST' && request.url === '/api/agreements'
    );
    expect(formalization.request.body).toEqual({
      contractId: CONTRACT_ID,
      installmentsCount: 1,
      firstDueDate: '2026-12-06',
      expectedTotalAmount: 612
    });
    formalization.flush(agreement, { status: 201, statusText: 'Created' });
    fixture.detectChanges();
    flushLists([{ ...activeContract, status: 'Negotiated' }], [agreementSummary]);

    expect(view.textContent).toContain('Acordo formalizado');
    expect(view.textContent).not.toContain('Dívida atualizada');
    const billets = rowsOf('Boletos do acordo');
    expect(billets.length).toBe(1);
    expect(billets[0]).toContain(DIGITABLE_LINE);
    expect(billets[0]).toContain('Ver boleto');
    expect(rowsOf('Acordos formalizados')[0]).toContain('CT-2026-001');
    expect(rowsOf('Contratos da carteira')[0]).not.toContain('Calcular dívida');
  });

  it('shows the API message and asks for a new simulation when the formalization is refused', () => {
    flushLists([activeContract], []);
    click('Calcular dívida');
    backend.expectOne(`/api/contracts/${CONTRACT_ID}/debt`).flush(debt);
    fixture.detectChanges();
    click('Simular');
    backend.expectOne('/api/agreements/simulation').flush(simulation);
    fixture.detectChanges();

    click('Formalizar acordo');
    backend
      .expectOne(request => request.method === 'POST' && request.url === '/api/agreements')
      .flush(
        { title: 'Conflict', status: 409, detail: 'Os valores da simulação estão desatualizados. Refaça a simulação.' },
        { status: 409, statusText: 'Conflict' }
      );
    fixture.detectChanges();

    expect(view.querySelector('[role="alert"]')?.textContent).toContain('Refaça a simulação.');
    expect(view.textContent).not.toContain('Formalizar acordo');
    expect(view.textContent).toContain('Dívida atualizada');
  });

  it('opens an agreement from the history with its calculation memory and boletos', () => {
    flushLists([], [agreementSummary]);

    click('Ver acordo');
    backend.expectOne(`/api/agreements/${AGREEMENT_ID}`).flush(agreement);
    fixture.detectChanges();

    expect(view.textContent).toContain('Detalhe do acordo');
    expect(rowsOf('Memória de cálculo por parcela')[0]).toContain('07/10/2026');
    expect(rowsOf('Boletos do acordo')[0]).toContain(DIGITABLE_LINE);
  });
});
