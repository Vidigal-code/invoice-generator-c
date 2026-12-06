import { AgreementStatus } from '../models/agreement.model';
import { UserRole } from '../models/auth.model';
import { ContractStatus, WalletPortfolio } from '../models/contract.model';

export const WALLET_LABELS: Readonly<Record<WalletPortfolio, string>> = {
  Standard: 'Carteira padrão'
};

export const CONTRACT_STATUS_LABELS: Readonly<Record<ContractStatus, string>> = {
  Active: 'Ativo',
  Negotiated: 'Negociado',
  Closed: 'Encerrado',
  Cancelled: 'Cancelado'
};

export const AGREEMENT_STATUS_LABELS: Readonly<Record<AgreementStatus, string>> = {
  Active: 'Ativo',
  Completed: 'Concluído',
  Broken: 'Quebrado'
};

export const USER_ROLE_LABELS: Readonly<Record<UserRole, string>> = {
  Admin: 'Administrador',
  User: 'Usuário'
};

export const AUDIT_ACTION_LABELS: Readonly<Partial<Record<string, string>>> = {
  LoginSucceeded: 'Login realizado',
  LoginFailed: 'Login recusado',
  UserRegistered: 'Usuário cadastrado',
  UserUpdated: 'Usuário alterado',
  PasswordReset: 'Senha redefinida',
  ContractCreated: 'Contrato criado',
  ContractUpdated: 'Contrato alterado',
  ContractCancelled: 'Contrato cancelado',
  AgreementFormalized: 'Acordo formalizado'
};

export const AUDIT_ENTITY_LABELS: Readonly<Partial<Record<string, string>>> = {
  User: 'Usuário',
  Contract: 'Contrato'
};
