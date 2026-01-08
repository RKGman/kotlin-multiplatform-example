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
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';

import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { UserCapacityRequest } from '../../models/capacity.model';
import * as BakersMateShared from '@bakersmate/shared';
import { MessageDialogComponent, MessageDialogData } from '../message-dialog/message-dialog.component';

@Component({
  selector: 'app-settings',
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
    MatCheckboxModule,
    MatToolbarModule,
    MatDialogModule,
    MatTooltipModule
  ],
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.scss'
})
export class SettingsComponent implements OnInit {
  settingsForm!: FormGroup;
  loading = false;
  saving = false;
  loggingOut = false;

  constructor(
    private fb: FormBuilder,
    // private capacityService: CapacityService,
    private sdk: KotlinSdkService,
    private router: Router,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.initializeForm();
    this.loadUserCapacity();
  }

  initializeForm(): void {
    this.settingsForm = this.fb.group({
      workingDays: this.fb.group({
        Mon: [false],
        Tue: [false],
        Wed: [false],
        Thu: [false],
        Fri: [false],
        Sat: [false],
        Sun: [false]
      }),
      workingHoursStart: ['', [Validators.required, Validators.pattern(/^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$/)]],
      workingHoursEnd: ['', [Validators.required, Validators.pattern(/^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$/)]],
      maxActiveWorkHoursPerDay: ['', [Validators.required, Validators.min(0.5), Validators.max(24)]],
      numberOfOvens: ['', [Validators.required, Validators.min(1)]],
      ovenCapacity: ['', [Validators.required, Validators.min(1)]],
      numberOfMixingBowls: ['', [Validators.required, Validators.min(1)]],
      numberOfProofingBaskets: ['', [Validators.required, Validators.min(1)]]
    });
  }

  async loadUserCapacity(): Promise<void> {
    this.loading = true;

    try {
      const response = await this.sdk.capacity.getUserCapacity();
      this.loading = false;

      if (response.success && response.data) {
        // Populate form with existing data
        const data = response.data;

        // Convert Kotlin List to JavaScript Array
        const workingDays = (data.workingDays as any).toArray ? (data.workingDays as any).toArray() : data.workingDays;

        // Set working days
        const workingDaysGroup = this.settingsForm.get('workingDays') as FormGroup;
        workingDays.forEach((day: string) => {
          if (workingDaysGroup.get(day)) {
            workingDaysGroup.get(day)?.setValue(true);
          }
        });

        // Set other fields
        this.settingsForm.patchValue({
          workingHoursStart: data.workingHoursStart,
          workingHoursEnd: data.workingHoursEnd,
          maxActiveWorkHoursPerDay: data.maxActiveWorkHoursPerDay,
          numberOfOvens: data.numberOfOvens,
          ovenCapacity: data.ovenCapacity,
          numberOfMixingBowls: data.numberOfMixingBowls,
          numberOfProofingBaskets: data.numberOfProofingBaskets
        });
      } else {
        // No existing data, set default values
        this.setDefaultValues();
      }
    } catch (error) {
      this.loading = false;
      console.error('Error loading user capacity:', error);
      // Set default values on error
      this.setDefaultValues();
      this.showMessageDialog('Error Loading Settings', 'Could not load existing settings. Using defaults.', 'error');
    }
  }

  setDefaultValues(): void {
    const workingDaysGroup = this.settingsForm.get('workingDays') as FormGroup;
    ['Mon', 'Tue', 'Wed', 'Thu', 'Fri'].forEach(day => {
      workingDaysGroup.get(day)?.setValue(true);
    });

    this.settingsForm.patchValue({
      workingHoursStart: '08:00',
      workingHoursEnd: '17:00',
      maxActiveWorkHoursPerDay: 8,
      numberOfOvens: 1,
      ovenCapacity: 2,
      numberOfMixingBowls: 2,
      numberOfProofingBaskets: 4
    });
  }

  async onSave(): Promise<void> {
    if (this.settingsForm.invalid) {
      this.settingsForm.markAllAsTouched();
      return;
    }

    this.saving = true;

    // Convert working days checkboxes to array
    const workingDaysGroup = this.settingsForm.get('workingDays') as FormGroup;
    const workingDays: string[] = [];
    ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'].forEach(day => {
      if (workingDaysGroup.get(day)?.value) {
        workingDays.push(day);
      }
    });

    try {
      // Create proper Kotlin UserCapacityRequest instance
      console.log('[Settings] Creating UserCapacityRequest with data:', {
        workingDays,
        workingHoursStart: this.settingsForm.value.workingHoursStart,
        workingHoursEnd: this.settingsForm.value.workingHoursEnd,
        maxActiveWorkHoursPerDay: this.settingsForm.value.maxActiveWorkHoursPerDay,
        numberOfOvens: this.settingsForm.value.numberOfOvens,
        ovenCapacity: this.settingsForm.value.ovenCapacity,
        numberOfMixingBowls: this.settingsForm.value.numberOfMixingBowls,
        numberOfProofingBaskets: this.settingsForm.value.numberOfProofingBaskets
      });

      // Use the helper function in the SDK to create the request
      // This handles JavaScript array to Kotlin List conversion internally
      const request = this.sdk.capacity.createUserCapacityRequest(
        workingDays,
        this.settingsForm.value.workingHoursStart,
        this.settingsForm.value.workingHoursEnd,
        this.settingsForm.value.maxActiveWorkHoursPerDay,
        this.settingsForm.value.numberOfOvens,
        this.settingsForm.value.ovenCapacity,
        this.settingsForm.value.numberOfMixingBowls,
        this.settingsForm.value.numberOfProofingBaskets
      );

      console.log('[Settings] Kotlin request object created successfully');

      console.log('[Settings] Calling saveUserCapacity...');
      const response = await this.sdk.capacity.saveUserCapacity(request);
      console.log('[Settings] Response received:', response);
      this.saving = false;

      if (response && response.success) {
        console.log('[Settings] Success!');
        this.showMessageDialog('Success', 'Settings saved successfully', 'success');
      } else {
        console.log('[Settings] Failed response:', response);
        console.log('[Settings] Response message:', response?.message);
        console.log('[Settings] Response errors:', response?.errors);

        // Convert Kotlin ArrayList to JavaScript array
        const errors = (response?.errors as any)?.toArray ? (response?.errors as any).toArray() : response?.errors;
        console.log('[Settings] Errors as array:', errors);

        let errorMessage = response?.message || 'Failed to save settings';
        if (errors && errors.length > 0) {
          errorMessage = errors.join(', ');
        }

        this.showMessageDialog('Error', errorMessage, 'error');
      }
    } catch (error: any) {
      this.saving = false;
      console.error('[Settings] Error saving user capacity:', error);
      console.error('[Settings] Error type:', typeof error);
      console.error('[Settings] Error keys:', Object.keys(error));
      console.error('[Settings] Error stringified:', JSON.stringify(error, null, 2));

      let errorMessage = 'An error occurred while saving settings';
      if (error.error?.errors && error.error.errors.length > 0) {
        errorMessage = error.error.errors.join(', ');
      } else if (error.error?.message) {
        errorMessage = error.error.message;
      } else if (error.message) {
        errorMessage = error.message;
      }

      this.showMessageDialog('Error', errorMessage, 'error');
    }
  }

  getErrorMessage(fieldName: string): string {
    const field = this.settingsForm.get(fieldName);

    if (field?.hasError('required')) {
      return `${this.formatFieldName(fieldName)} is required`;
    }
    if (field?.hasError('pattern')) {
      return 'Time must be in HH:mm format (e.g., 08:30)';
    }
    if (field?.hasError('min')) {
      const minValue = field.errors?.['min'].min;
      return `Value must be at least ${minValue}`;
    }
    if (field?.hasError('max')) {
      const maxValue = field.errors?.['max'].max;
      return `Value cannot exceed ${maxValue}`;
    }

    return '';
  }

  formatFieldName(fieldName: string): string {
    return fieldName
      .replace(/([A-Z])/g, ' $1')
      .replace(/^./, str => str.toUpperCase())
      .trim();
  }

  goToDashboard(): void {
    this.router.navigate(['/dashboard']);
  }

  onLogout(): void {
    this.loggingOut = true;
    this.sdk.auth.logout();
    this.router.navigate(['/login']);
  }

  showMessageDialog(title: string, message: string, type: 'success' | 'error'): void {
    this.dialog.open(MessageDialogComponent, {
      width: '500px',
      data: { title, message, type } as MessageDialogData,
      disableClose: false
    });
  }
}
