import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, from } from 'rxjs';
import { KotlinSdkService } from '../core/services/kotlin-sdk.service';
import { ApiResponse } from '../models/api-response.model';
import {
  RegisterRequest,
  RegisterResponse,
  LoginRequest,
  LoginResponse,
  ForgotPasswordRequest,
  ForgotPasswordResponse,
  ResetPasswordRequest,
  ResetPasswordResponse,
  LogoutResponse,
  User
} from '../models/auth.model';

/**
 * Angular AuthService - Adapter for Kotlin SDK AuthService
 *
 * This service provides an Angular-friendly interface to the Kotlin SDK's
 * authentication functionality. It wraps the Kotlin SDK's Promise-based API
 * with RxJS Observables and maintains reactive user state for Angular components.
 *
 * All actual authentication logic is handled by the Kotlin SDK's AuthServiceJS.
 */
@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject: BehaviorSubject<User | null>;
  public currentUser$: Observable<User | null>;
  private pollInterval: any;

  constructor(private kotlinSdk: KotlinSdkService) {
    // Initialize with current user from Kotlin SDK
    const currentUser = this.kotlinSdk.auth.getCurrentUser();
    this.currentUserSubject = new BehaviorSubject<User | null>(currentUser);
    this.currentUser$ = this.currentUserSubject.asObservable();

    // Poll the Kotlin SDK for user state changes
    // This bridges Kotlin's StateFlow pattern to Angular's Observable pattern
    this.startUserPolling();
  }

  /**
   * Start polling the Kotlin SDK for user state changes
   */
  private startUserPolling(): void {
    // Poll every 500ms to sync Kotlin SDK's StateFlow with Angular's BehaviorSubject
    this.pollInterval = setInterval(() => {
      const currentUser = this.kotlinSdk.auth.getCurrentUser();
      if (currentUser !== this.currentUserSubject.value) {
        this.currentUserSubject.next(currentUser);
      }
    }, 500);
  }

  /**
   * Get the current user value
   */
  public get currentUserValue(): User | null {
    return this.kotlinSdk.auth.getCurrentUser();
  }

  /**
   * Check if user is authenticated
   */
  public get isAuthenticated(): boolean {
    return this.kotlinSdk.auth.isAuthenticated();
  }

  /**
   * Register a new user
   * Delegates to Kotlin SDK AuthService
   */
  register(request: RegisterRequest): Observable<ApiResponse<RegisterResponse>> {
    return from(this.kotlinSdk.auth.register(request) as Promise<any>);
  }

  /**
   * Login user
   * Delegates to Kotlin SDK AuthService
   */
  login(request: LoginRequest): Observable<ApiResponse<LoginResponse>> {
    return from(this.kotlinSdk.auth.login(request) as Promise<any>);
  }

  /**
   * Logout user
   * Delegates to Kotlin SDK AuthService
   */
  logout(): Observable<ApiResponse<LogoutResponse>> {
    return from(this.kotlinSdk.auth.logout() as Promise<any>);
  }

  /**
   * Request password reset
   * Delegates to Kotlin SDK AuthService
   */
  forgotPassword(request: ForgotPasswordRequest): Observable<ApiResponse<ForgotPasswordResponse>> {
    return from(this.kotlinSdk.auth.forgotPassword(request) as Promise<any>);
  }

  /**
   * Reset password
   * Delegates to Kotlin SDK AuthService
   */
  resetPassword(request: ResetPasswordRequest): Observable<ApiResponse<ResetPasswordResponse>> {
    return from(this.kotlinSdk.auth.resetPassword(request) as Promise<any>);
  }

  /**
   * Get stored token
   * Delegates to Kotlin SDK AuthService
   */
  getToken(): string | null {
    return this.kotlinSdk.auth.getToken();
  }

  /**
   * Clean up polling interval when service is destroyed
   */
  ngOnDestroy(): void {
    if (this.pollInterval) {
      clearInterval(this.pollInterval);
    }
  }
}
