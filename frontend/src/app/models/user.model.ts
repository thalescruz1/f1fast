export interface User {
  id: number;
  username: string;
  email: string;
  balance: number;
  createdAt: string;
}

export interface AuthResponse {
  token: string;
  username: string;
  email: string;
  balance: number;
  expiresAt: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}
