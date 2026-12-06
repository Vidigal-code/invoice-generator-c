import { UserRole } from './auth.model';

export interface User {
  id: string;
  username: string;
  email: string;
  role: UserRole;
  isActive: boolean;
  createdAt: string;
}

export interface UpdateUserRequest {
  username: string;
  email: string;
  role: UserRole;
  isActive: boolean;
}

export interface AuditLog {
  id: number;
  occurredAt: string;
  userId: string | null;
  username: string | null;
  action: string;
  entityName: string;
  entityId: string | null;
  details: string | null;
  ipAddress: string | null;
}

export interface AuditLogFilter {
  entityName?: string;
  entityId?: string;
  action?: string;
}
