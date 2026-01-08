export interface RegisterRequest {
  email: string;
  password: string;
}

export interface RegisterResponse {
  userId: string;
  email: string;
  token: string;
  message: string;
}

export interface LoginRequest {
  email: string;
  password: string;
  rememberMe: boolean;
}

export interface LoginResponse {
  userId: string;
  email: string;
  token: string;
  expiresInHours: number;
  message: string;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ForgotPasswordResponse {
  message: string;
  resetToken?: string;
  tokenExpiry?: Date;
}

export interface ResetPasswordRequest {
  token: string;
  newPassword: string;
}

export interface ResetPasswordResponse {
  userId: string;
  email: string;
  token: string;
  expiresInHours: number;
  message: string;
}

export interface LogoutResponse {
  message: string;
}

export interface User {
  userId: string;
  email: string;
  token: string;
}
