import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatIconModule
  ],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.scss'
})
export class ForgotPasswordComponent implements OnInit {
  forgotPasswordForm!: FormGroup;
  loading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private fb: FormBuilder,
    private sdk: KotlinSdkService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Initialize form first to prevent template errors
    this.forgotPasswordForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });

    // If already logged in, redirect to dashboard
    if (this.sdk.auth.isAuthenticated()) {
      this.router.navigate(['/dashboard']);
    }
  }

  async onSubmit(): Promise<void> {
    if (this.forgotPasswordForm.invalid) {
      this.forgotPasswordForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const { email } = this.forgotPasswordForm.value;

    try {
      const response = await this.sdk.auth.forgotPassword({ email });
      this.loading = false;

      if (response.success) {
        this.successMessage = response.message || 'Password reset instructions have been sent to your email.';
        // Optionally clear the form
        this.forgotPasswordForm.reset();
      } else {
        this.errorMessage = response.message || 'Failed to send reset email';
      }
    } catch (error: any) {
      this.loading = false;
      // Handle HTTP errors
      if (error.error?.message) {
        this.errorMessage = error.error.message;
      } else if (error.error?.errors && error.error.errors.length > 0) {
        this.errorMessage = error.error.errors.join(', ');
      } else {
        this.errorMessage = 'An error occurred. Please try again.';
      }
      console.error('Forgot password error:', error);
    }
  }

  getErrorMessage(): string {
    const email = this.forgotPasswordForm.get('email');

    if (email?.hasError('required')) {
      return 'Email is required';
    }
    if (email?.hasError('email')) {
      return 'Please enter a valid email address';
    }

    return '';
  }
}
