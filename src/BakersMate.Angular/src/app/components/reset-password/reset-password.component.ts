import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';

@Component({
  selector: 'app-reset-password',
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
    MatIconModule,
    MatListModule
  ],
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.scss'
})
export class ResetPasswordComponent implements OnInit {
  resetPasswordForm!: FormGroup;
  loading = false;
  errorMessage = '';
  successMessage = '';
  hidePassword = true;
  hideConfirmPassword = true;

  email = '';
  token = '';

  // Password requirement checks
  passwordRequirements = {
    minLength: false,
    hasUppercase: false,
    hasLowercase: false,
    hasNumber: false,
    hasSpecialChar: false
  };

  constructor(
    private fb: FormBuilder,
    private sdk: KotlinSdkService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    // Initialize form first to prevent template errors
    this.resetPasswordForm = this.fb.group({
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        this.passwordStrengthValidator()
      ]],
      confirmPassword: ['', [Validators.required]]
    }, {
      validators: this.passwordMatchValidator()
    });

    // Watch password changes to update requirements display
    this.resetPasswordForm.get('password')?.valueChanges.subscribe(password => {
      this.updatePasswordRequirements(password || '');
    });

    // Get email and token from query params
    this.route.queryParams.subscribe(params => {
      this.email = params['email'] || '';
      this.token = params['token'] || '';

      // If no token or email, redirect to forgot password page
      if (!this.email || !this.token) {
        this.errorMessage = 'Invalid or missing reset link. Please request a new password reset.';
      }
    });

    // If already logged in, redirect to dashboard
    if (this.sdk.auth.isAuthenticated()) {
      this.router.navigate(['/dashboard']);
    }
  }

  // Custom validator for password strength
  passwordStrengthValidator() {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (!value) {
        return null;
      }

      const hasUppercase = /[A-Z]/.test(value);
      const hasLowercase = /[a-z]/.test(value);
      const hasNumber = /\d/.test(value);
      const hasSpecialChar = /[!@#$%^&*(),.?":{}|<>]/.test(value);

      const passwordValid = hasUppercase && hasLowercase && hasNumber && hasSpecialChar;

      return passwordValid ? null : { passwordStrength: true };
    };
  }

  // Custom validator to check if passwords match
  passwordMatchValidator() {
    return (formGroup: AbstractControl): ValidationErrors | null => {
      const password = formGroup.get('password')?.value;
      const confirmPassword = formGroup.get('confirmPassword')?.value;

      if (!confirmPassword) {
        return null;
      }

      return password === confirmPassword ? null : { passwordMismatch: true };
    };
  }

  updatePasswordRequirements(password: string): void {
    this.passwordRequirements = {
      minLength: password.length >= 8,
      hasUppercase: /[A-Z]/.test(password),
      hasLowercase: /[a-z]/.test(password),
      hasNumber: /\d/.test(password),
      hasSpecialChar: /[!@#$%^&*(),.?":{}|<>]/.test(password)
    };
  }

  async onSubmit(): Promise<void> {
    if (this.resetPasswordForm.invalid) {
      this.resetPasswordForm.markAllAsTouched();
      return;
    }

    if (!this.email || !this.token) {
      this.errorMessage = 'Invalid or missing reset link.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const { password } = this.resetPasswordForm.value;

    try {
      const response = await this.sdk.auth.resetPassword({
        email: this.email,
        token: this.token,
        newPassword: password
      });
      this.loading = false;

      if (response.success) {
        this.successMessage = response.message || 'Password reset successfully!';
        // Wait 2 seconds then redirect to login
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 2000);
      } else {
        this.errorMessage = response.message || 'Password reset failed';
      }
    } catch (error: any) {
      this.loading = false;
      // Handle HTTP errors
      if (error.error?.message) {
        this.errorMessage = error.error.message;
      } else if (error.error?.errors && error.error.errors.length > 0) {
        this.errorMessage = error.error.errors.join(', ');
      } else {
        this.errorMessage = 'An error occurred during password reset. Please try again.';
      }
      console.error('Reset password error:', error);
    }
  }

  getErrorMessage(fieldName: string): string {
    const field = this.resetPasswordForm.get(fieldName);

    if (field?.hasError('required')) {
      return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} is required`;
    }
    if (field?.hasError('minlength')) {
      const minLength = field.errors?.['minlength'].requiredLength;
      return `Password must be at least ${minLength} characters`;
    }
    if (field?.hasError('passwordStrength')) {
      return 'Password does not meet strength requirements';
    }

    // Check for password mismatch at form level
    if (fieldName === 'confirmPassword' && this.resetPasswordForm.hasError('passwordMismatch')) {
      return 'Passwords do not match';
    }

    return '';
  }
}
