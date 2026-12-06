export type AgreementStatus = 'Active' | 'Completed' | 'Broken';

export type BilletStatus = 'Pending' | 'Paid' | 'Cancelled';

export interface AgreementSimulationRequest {
  contractId: string;
  installmentsCount: number;
  firstDueDate: string;
}

export interface AgreementRequest extends AgreementSimulationRequest {
  expectedTotalAmount: number;
}

export interface PlannedInstallment {
  number: number;
  dueDate: string;
  amount: number;
}

export interface AgreementSimulation {
  contractId: string;
  referenceDate: string;
  principalAmount: number;
  penaltyAmount: number;
  interestAmount: number;
  chargesDiscountPercent: number;
  discountAmount: number;
  totalAmount: number;
  installments: PlannedInstallment[];
}

export interface AgreementSummary {
  id: string;
  contractId: string;
  contractNumber: string;
  debtorName: string;
  status: AgreementStatus;
  createdAt: string;
  totalAmount: number;
  installmentsCount: number;
}

export interface AgreementItem {
  installmentNumber: number;
  dueDate: string;
  principal: number;
  daysOverdue: number;
  penalty: number;
  interest: number;
  total: number;
}

export interface Billet {
  id: number;
  number: number;
  dueDate: string;
  amount: number;
  status: BilletStatus;
  digitableLine: string;
}

export interface Agreement {
  id: string;
  contractId: string;
  contractNumber: string;
  debtorName: string;
  debtorDocument: string;
  status: AgreementStatus;
  createdAt: string;
  referenceDate: string;
  rulesVersion: string;
  penaltyPercent: number;
  monthlyInterestPercent: number;
  chargesDiscountPercent: number;
  principalAmount: number;
  penaltyAmount: number;
  interestAmount: number;
  discountAmount: number;
  totalAmount: number;
  items: AgreementItem[];
  billets: Billet[];
}
