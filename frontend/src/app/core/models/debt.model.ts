import { ContractStatus, WalletPortfolio } from './contract.model';

export interface CalculationEntry {
  number: number;
  dueDate: string;
  principal: number;
  daysOverdue: number;
  penalty: number;
  interest: number;
  total: number;
}

export interface InstallmentDebt extends CalculationEntry {
  installmentId: string;
}

export interface DiscountTier {
  maxInstallments: number;
  chargesDiscountPercent: number;
}

export interface NegotiationTerms {
  maxInstallments: number;
  minInstallmentAmount: number;
  minFirstDueDate: string;
  maxFirstDueDate: string;
  discountTiers: DiscountTier[];
}

export interface Debt {
  contractId: string;
  contractNumber: string;
  debtorName: string;
  portfolio: WalletPortfolio;
  contractStatus: ContractStatus;
  referenceDate: string;
  rulesVersion: string;
  penaltyPercent: number;
  monthlyInterestPercent: number;
  principalAmount: number;
  penaltyAmount: number;
  interestAmount: number;
  totalAmount: number;
  installments: InstallmentDebt[];
  terms: NegotiationTerms;
}
