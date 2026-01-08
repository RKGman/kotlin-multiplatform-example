import { LoginRequest, RegisterRequest, User, LoginResponse, RegisterResponse } from '../../models/auth.model';
import { ApiResponse } from '../../models/api-response.model';

/**
 * Authentication SDK Interface
 * Matches the Kotlin SDK AuthService API
 */
export interface IAuthSDK {
  /**
   * Register a new user account
   */
  register(request: RegisterRequest): Promise<ApiResponse<RegisterResponse>>;

  /**
   * Login with email and password
   */
  login(request: LoginRequest): Promise<ApiResponse<LoginResponse>>;

  /**
   * Logout the current user
   */
  logout(): Promise<ApiResponse<any>>;

  /**
   * Request password reset email
   */
  forgotPassword(request: { email: string }): Promise<ApiResponse<any>>;

  /**
   * Reset password with token
   */
  resetPassword(request: { email: string; token: string; newPassword: string }): Promise<ApiResponse<any>>;

  /**
   * Get the current user from storage
   */
  getCurrentUser(): User | null;

  /**
   * Check if a user is currently authenticated
   */
  isAuthenticated(): boolean;
}
