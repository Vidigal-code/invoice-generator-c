export type UserRole = 'Admin' | 'User';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}

export interface Session {
  id: string;
  username: string;
  email: string;
  role: UserRole;
}
