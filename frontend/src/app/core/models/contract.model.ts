export type WalletPortfolio = 'Standard';

export type ContractStatus = 'Active' | 'Negotiated' | 'Closed' | 'Cancelled';

export interface Contract {
  id: string;
  contractNumber: string;
  debtorName: string;
  debtorDocument: string;
  portfolio: WalletPortfolio;
  status: ContractStatus;
  originalValue: number;
  ownerUserId: string | null;
  ownerUsername: string | null;
  createdAt: string;
}

export interface ContractFilter {
  search?: string;
  status?: ContractStatus;
}

export interface CreateContractRequest {
  contractNumber: string;
  debtorName: string;
  debtorDocument: string;
  portfolio: WalletPortfolio;
  originalValue: number;
  installmentsCount: number;
  firstDueDate: string;
  ownerUserId: string | null;
}

export interface UpdateContractRequest {
  contractNumber: string;
  debtorName: string;
  debtorDocument: string;
  ownerUserId: string | null;
}

export interface CreatedContract {
  id: string;
}
