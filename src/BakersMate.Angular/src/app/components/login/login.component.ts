import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
// @ts-ignore - Kotlin SDK types
import * as BakersMateShared from '@bakersmate/shared';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCheckboxModule,
    MatProgressSpinnerModule,
    MatIconModule
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;
  loading = false;
  errorMessage = '';
  hidePassword = true;

  constructor(
    private fb: FormBuilder,
    private sdk: KotlinSdkService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Initialize form first to prevent template errors
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      rememberMe: [false]
    });

    // If already logged in, redirect to dashboard
    if (this.sdk.auth.isAuthenticated()) {
      this.router.navigate(['/dashboard']);
    }
  }

  async onSubmit(): Promise<void> {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    const { email, password, rememberMe } = this.loginForm.value;

    try {
      // Create proper Kotlin LoginRequest instance
      const LoginRequestClass = (BakersMateShared as any).com.bakersmate.shared.dto.auth.LoginRequest;
      const loginRequest = new LoginRequestClass(email, password, rememberMe);

      console.log('About to call SDK login with:', { email, password: '***', rememberMe });
      const response = await this.sdk.auth.login(loginRequest);
      console.log('SDK login returned:', response);
      this.loading = false;

      if (response.success) {
        // Navigate to dashboard on successful login
        this.router.navigate(['/dashboard']);
      } else {
        // Handle unsuccessful response
        this.errorMessage = response.message || 'Login failed';
      }
    } catch (error: any) {
      this.loading = false;
      console.error('Login error caught:', error);
      console.error('Error type:', typeof error);
      console.error('Error message:', error?.message);
      console.error('Error toString:', error?.toString());
      console.error('Full error object:', JSON.stringify(error, null, 2));

      // Handle HTTP errors
      if (error.error?.message) {
        this.errorMessage = error.error.message;
      } else if (error.error?.errors && error.error.errors.length > 0) {
        this.errorMessage = error.error.errors.join(', ');
      } else if (error?.message) {
        this.errorMessage = error.message;
      } else {
        this.errorMessage = 'An error occurred. Please try again.';
      }
      console.error('Display error message:', this.errorMessage);
    }
  }

  getErrorMessage(fieldName: string): string {
    const field = this.loginForm.get(fieldName);
    if (field?.hasError('required')) {
      return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} is required`;
    }
    if (field?.hasError('email')) {
      return 'Please enter a valid email address';
    }
    if (field?.hasError('minlength')) {
      const minLength = field.errors?.['minlength'].requiredLength;
      return `Password must be at least ${minLength} characters`;
    }
    return '';
  }
}
