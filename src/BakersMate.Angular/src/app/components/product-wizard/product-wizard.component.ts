import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormArray } from '@angular/forms';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';
import { MatStepperModule } from '@angular/material/stepper';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { Observable } from 'rxjs';
import { map, startWith } from 'rxjs/operators';

import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { CreateProductRequest, CreateProductStepRequest, CreateProductIngredientRequest, Ingredient } from '../../models/product.model';

@Component({
  selector: 'app-product-wizard',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    ReactiveFormsModule,
    MatStepperModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatCheckboxModule,
    MatIconModule,
    MatCardModule,
    MatTableModule,
    MatChipsModule,
    MatToolbarModule,
    MatExpansionModule,
    MatTooltipModule,
    MatAutocompleteModule,
    MatProgressSpinnerModule,
    DragDropModule
  ],
  templateUrl: './product-wizard.component.html',
  styleUrl: './product-wizard.component.scss'
})
export class ProductWizardComponent implements OnInit {
  basicInfoForm!: FormGroup;
  stepsForm!: FormGroup;
  ingredientsForm!: FormGroup;

  availableIngredients: Ingredient[] = [];
  filteredIngredients: Map<number, Observable<Ingredient[]>> = new Map();
  categories = ['Bread', 'Cake', 'Pastry', 'Cookie', 'Other'];
  ingredientCategories = ['Flour', 'Liquid', 'Fat', 'Sugar', 'Salt', 'Leavening', 'Dairy', 'Eggs', 'Other'];

  submitting = false;
  loggingOut = false;
  loading = false;
  error: string | null = null;
  expandedStepIndex: number = 0; // Track which step panel is expanded
  expandedIngredientIndex: number = 0; // Track which ingredient panel is expanded

  // Edit mode properties
  isEditMode = false;
  productId: string | null = null;
  activeOrderCount = 0;

  constructor(
    private fb: FormBuilder,
    // private productService: ProductService,
    private sdk: KotlinSdkService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  async ngOnInit(): Promise<void> {
    // Load system ingredients
    try {
      // getAllIngredients returns Array directly, not a Promise
      const ingredients = this.sdk.products.getAllIngredients();
      this.availableIngredients = Array.from(ingredients);
    } catch (err) {
      console.error('Error loading ingredients:', err);
      this.availableIngredients = [];
    }

    this.initializeForms();

    // Check if we're in edit mode
    this.productId = this.route.snapshot.paramMap.get('id');
    if (this.productId) {
      this.isEditMode = true;
      this.loadProductData(this.productId);
    } else {
      // Set up autocomplete for initial ingredient only in create mode
      this.setupIngredientAutocomplete(0);
    }
  }

  initializeForms(): void {
    // Step 1: Basic Info
    this.basicInfoForm = this.fb.group({
      productName: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', Validators.maxLength(1000)],
      category: ['Bread', Validators.required],
      yieldDescription: ['', Validators.maxLength(100)],
      defaultBatchCapacity: [1, [Validators.required, Validators.min(1), Validators.max(1000)]]
    });

    // Step 2: Production Steps
    this.stepsForm = this.fb.group({
      steps: this.fb.array([this.createStepFormGroup()])
    });

    // Step 3: Ingredients
    this.ingredientsForm = this.fb.group({
      ingredients: this.fb.array([this.createIngredientFormGroup()])
    });
  }

  createStepFormGroup(): FormGroup {
    const currentStepCount = this.stepsForm ? this.steps.length : 0;
    return this.fb.group({
      stepOrder: [currentStepCount + 1, Validators.required],
      stepName: ['', Validators.required],
      durationHours: [0, [Validators.required, Validators.min(0)]],
      durationMinutes: [1, [Validators.required, Validators.min(0)]],
      isActiveWork: [true],
      temperatureMin: [null],
      temperatureMax: [null],
      equipmentNeeded: [''],
      equipmentCapacity: [null],
      instructions: ['']
    }, { validators: this.durationValidator });
  }

  // Custom validator to ensure duration is greater than 0
  durationValidator(group: FormGroup): {[key: string]: boolean} | null {
    const hours = group.get('durationHours')?.value || 0;
    const minutes = group.get('durationMinutes')?.value || 0;

    if (hours === 0 && minutes === 0) {
      return { 'zeroDuration': true };
    }
    return null;
  }

  createIngredientFormGroup(): FormGroup {
    const currentIngredientCount = this.ingredientsForm ? this.ingredients.length : 0;
    return this.fb.group({
      isCustomIngredient: [false],
      ingredientName: [''], // For autocomplete display
      ingredientId: ['', Validators.required],
      customIngredientName: [''],
      quantityPerYield: [null, [Validators.required, Validators.min(0.001)]],
      unit: ['grams', Validators.required],
      bakersPercentage: [null],
      category: ['Flour', Validators.required],
      sortOrder: [currentIngredientCount + 1, Validators.required],
      isKeyIngredient: [false],
      notes: ['']
    });
  }

  get steps(): FormArray {
    return this.stepsForm.get('steps') as FormArray;
  }

  get ingredients(): FormArray {
    return this.ingredientsForm.get('ingredients') as FormArray;
  }

  addStep(): void {
    this.steps.push(this.createStepFormGroup());
    // Expand the newly added step
    this.expandedStepIndex = this.steps.length - 1;
  }

  removeStep(index: number): void {
    if (this.steps.length > 1) {
      this.steps.removeAt(index);
      // Update step orders
      this.updateStepOrders();
      // Adjust expanded index if needed
      if (this.expandedStepIndex >= this.steps.length) {
        this.expandedStepIndex = this.steps.length - 1;
      }
    }
  }

  dropStep(event: CdkDragDrop<any[]>): void {
    const step = this.steps.at(event.previousIndex);
    this.steps.removeAt(event.previousIndex);
    this.steps.insert(event.currentIndex, step);
    this.updateStepOrders();
    this.expandedStepIndex = event.currentIndex;
  }

  updateStepOrders(): void {
    this.steps.controls.forEach((control, i) => {
      control.get('stepOrder')?.setValue(i + 1);
    });
  }

  addIngredient(): void {
    const newIngredient = this.createIngredientFormGroup();
    const index = this.ingredients.length;
    this.ingredients.push(newIngredient);

    // Set up autocomplete filtering for this ingredient
    this.setupIngredientAutocomplete(index);

    // Expand the newly added ingredient
    this.expandedIngredientIndex = index;
  }

  setupIngredientAutocomplete(index: number): void {
    const ingredientControl = this.ingredients.at(index);
    const ingredientNameControl = ingredientControl.get('ingredientName');

    if (ingredientNameControl) {
      this.filteredIngredients.set(index, ingredientNameControl.valueChanges.pipe(
        startWith(''),
        map(value => this._filterIngredients(value || ''))
      ));
    }
  }

  private _filterIngredients(value: string): Ingredient[] {
    const filterValue = value.toLowerCase();
    // Exclude "Other" from autocomplete results
    return this.availableIngredients
      .filter(ing => ing.ingredientName.toLowerCase() !== 'other')
      .filter(ing => ing.ingredientName.toLowerCase().includes(filterValue));
  }

  onIngredientSelected(index: number, ingredient: Ingredient): void {
    const ingredientControl = this.ingredients.at(index);

    // Ensure we're extracting just the ID string, not the whole object
    const ingredientId = typeof ingredient === 'object' ? ingredient.id : ingredient;
    const ingredientName = typeof ingredient === 'object' ? ingredient.ingredientName : '';
    const defaultUnit = typeof ingredient === 'object' ? ingredient.defaultUnit : 'grams';
    const category = typeof ingredient === 'object' ? ingredient.category : 'Other';

    ingredientControl.patchValue({
      ingredientId: ingredientId,
      ingredientName: ingredientName,
      unit: defaultUnit,
      category: category
    });
  }

  displayIngredientFn(ingredient: Ingredient | string): string {
    if (typeof ingredient === 'string') {
      return ingredient;
    }
    return ingredient && ingredient.ingredientName ? ingredient.ingredientName : '';
  }

  onCustomIngredientChange(index: number): void {
    const ingredientControl = this.ingredients.at(index);
    const isCustom = ingredientControl.get('isCustomIngredient')?.value;

    if (isCustom) {
      // Clear predefined ingredient selection
      ingredientControl.patchValue({
        ingredientId: '20000000-0000-0000-0000-000000000005', // "Other" ID
        ingredientName: '',
        customIngredientName: '',
        unit: 'grams',
        category: 'Other'
      });
      // Make custom name required
      ingredientControl.get('customIngredientName')?.setValidators([Validators.required]);
    } else {
      // Clear custom ingredient name
      ingredientControl.patchValue({
        ingredientId: '',
        customIngredientName: ''
      });
      // Remove custom name requirement
      ingredientControl.get('customIngredientName')?.clearValidators();
    }
    ingredientControl.get('customIngredientName')?.updateValueAndValidity();
  }

  removeIngredient(index: number): void {
    if (this.ingredients.length > 1) {
      this.ingredients.removeAt(index);
      // Update sort orders
      this.ingredients.controls.forEach((control, i) => {
        control.get('sortOrder')?.setValue(i + 1);
      });
      // Adjust expanded index if needed
      if (this.expandedIngredientIndex >= this.ingredients.length) {
        this.expandedIngredientIndex = this.ingredients.length - 1;
      }
    }
  }

  dropIngredient(event: CdkDragDrop<any[]>): void {
    const ingredient = this.ingredients.at(event.previousIndex);
    this.ingredients.removeAt(event.previousIndex);
    this.ingredients.insert(event.currentIndex, ingredient);
    // Update sort orders
    this.ingredients.controls.forEach((control, i) => {
      control.get('sortOrder')?.setValue(i + 1);
    });
    this.expandedIngredientIndex = event.currentIndex;
  }


  async loadProductData(productId: string): Promise<void> {
    this.loading = true;
    this.error = null;

    try {
      const response = await this.sdk.products.getProductById(productId);
      this.loading = false;

      if (response.success && response.data) {
        const product = response.data;

        // Store active order count for warning display
        this.activeOrderCount = product.activeOrderCount || 0;

        // Populate basic info form
        this.basicInfoForm.patchValue({
          productName: product.productName,
          description: product.description,
          category: product.category,
          yieldDescription: product.yieldDescription,
          defaultBatchCapacity: product.defaultBatchCapacity
        });

        // Clear and populate steps
        this.steps.clear();
        // Convert Kotlin List to JavaScript Array
        const steps = (product.steps as any).toArray ? (product.steps as any).toArray() : product.steps;
        steps.forEach((step: any, index: number) => {
          this.steps.push(this.fb.group({
            stepOrder: [step.stepOrder, Validators.required],
            stepName: [step.stepName, [Validators.required, Validators.maxLength(200)]],
            durationHours: [step.durationHours, [Validators.required, Validators.min(0)]],
            durationMinutes: [step.durationMinutes, [Validators.required, Validators.min(0), Validators.max(59)]],
            isActiveWork: [step.isActiveWork],
            temperatureMin: [step.temperatureMin],
            temperatureMax: [step.temperatureMax],
            equipmentNeeded: [step.equipmentNeeded, Validators.maxLength(200)],
            equipmentCapacity: [step.equipmentCapacity],
            instructions: [step.instructions, Validators.maxLength(2000)]
          }));
        });

        // Clear and populate ingredients
        this.ingredients.clear();
        // Convert Kotlin List to JavaScript Array
        const ingredients = (product.ingredients as any).toArray ? (product.ingredients as any).toArray() : product.ingredients;
        ingredients.forEach((ingredient: any, index: number) => {
          this.ingredients.push(this.fb.group({
            ingredientId: [ingredient.ingredientId, Validators.required],
            ingredientName: [ingredient.ingredientName],
            customIngredientName: [ingredient.customIngredientName],
            quantityPerYield: [ingredient.quantityPerYield, [Validators.required, Validators.min(0.001)]],
            unit: [ingredient.unit, Validators.required],
            bakersPercentage: [ingredient.bakersPercentage],
            category: [ingredient.category, Validators.required],
            sortOrder: [ingredient.sortOrder, Validators.required],
            isKeyIngredient: [ingredient.isKeyIngredient],
            isCustomIngredient: [false],
            notes: [ingredient.notes, Validators.maxLength(500)]
          }));
          this.setupIngredientAutocomplete(index);
        });
      } else {
        this.error = response.message || 'Failed to load product';
      }
    } catch (err: any) {
      this.loading = false;
      this.error = 'Failed to load product. Please try again.';
      console.error('Error loading product:', err);
    }
  }

  getFormData(): CreateProductRequest {
    const basicInfo = this.basicInfoForm.value;

    // Use SDK helper to create step requests
    const stepsArray = this.steps.controls.map(control => {
      const value = control.value;
      return this.sdk.products.createProductStepRequest(
        value.stepOrder,
        value.stepName,
        value.durationHours,
        value.durationMinutes,
        value.isActiveWork,
        value.temperatureMin,
        value.temperatureMax,
        value.equipmentNeeded,
        value.equipmentCapacity,
        value.instructions
      );
    });

    // Use SDK helper to create ingredient requests
    const ingredientsArray = this.ingredients.controls.map(control => {
      const value = control.value;

      // Ensure ingredientId is a string GUID, not an object
      let ingredientId = value.ingredientId;
      if (typeof ingredientId === 'object' && ingredientId !== null) {
        ingredientId = ingredientId.id;
      }

      return this.sdk.products.createProductIngredientRequest(
        ingredientId,
        value.customIngredientName,
        value.quantityPerYield,
        value.unit,
        value.bakersPercentage,
        value.category,
        value.sortOrder,
        value.isKeyIngredient,
        value.notes
      );
    });

    // Use SDK helper to create the product request with proper List conversion
    return this.sdk.products.createProductRequest(
      basicInfo.productName,
      basicInfo.description,
      basicInfo.category,
      basicInfo.yieldDescription,
      basicInfo.defaultBatchCapacity,
      stepsArray,
      ingredientsArray
    );
  }

  async submitProduct(): Promise<void> {
    if (this.basicInfoForm.invalid || this.stepsForm.invalid || this.ingredientsForm.invalid) {
      this.error = 'Please fix all validation errors before submitting';
      return;
    }

    this.submitting = true;
    this.error = null;

    const successMessage = this.isEditMode
      ? 'Product template updated successfully!'
      : 'Product template created successfully!';

    try {
      let response;
      if (this.isEditMode && this.productId) {
        // For edit mode, use updateProduct with the full request
        const request = this.getFormData();
        response = await this.sdk.products.updateProduct(this.productId, request);
      } else {
        // For create mode, use createProduct with full request
        const request = this.getFormData();
        response = await this.sdk.products.createProduct(request);
      }

      if (response.success) {
        this.router.navigate(['/products'], {
          queryParams: { message: successMessage }
        });
      } else {
        this.error = response.message || `Failed to ${this.isEditMode ? 'update' : 'create'} product`;
        // Convert Kotlin errors ArrayList to JS array if needed
        if (response.errors) {
          const errors = (response.errors as any).toArray?.() || response.errors;
          if (Array.isArray(errors) && errors.length > 0) {
            this.error = errors.join('\n');
          }
        }
        this.submitting = false;
      }
    } catch (err: any) {
      // Display validation errors from API if available
      if (err.error?.errors) {
        const errors = (err.error.errors as any).toArray?.() || err.error.errors;
        if (Array.isArray(errors) && errors.length > 0) {
          this.error = errors.join('\n');
        }
      } else if (err.error?.message) {
        this.error = err.error.message;
      } else {
        this.error = `An error occurred while ${this.isEditMode ? 'updating' : 'creating'} the product`;
      }
      this.submitting = false;
      console.error(`Error ${this.isEditMode ? 'updating' : 'creating'} product:`, err);
    }
  }

  cancel(): void {
    this.router.navigate(['/products']);
  }

  onLogout(): void {
    this.loggingOut = true;
    this.sdk.auth.logout();
    this.router.navigate(['/login']);
  }

  getIngredientName(ingredientId: string, customName?: string, ingredientName?: string): string {
    // If custom name is provided, use it
    if (customName) {
      return customName;
    }
    // If ingredient name is provided (from autocomplete), use it
    if (ingredientName) {
      return ingredientName;
    }
    // Otherwise, look up by ID
    const ingredient = this.availableIngredients.find(i => i.id === ingredientId);
    return ingredient ? ingredient.ingredientName : 'Untitled Ingredient';
  }

  getStepValidationErrors(): string[] {
    const errors: string[] = [];
    this.steps.controls.forEach((step, index) => {
      if (step.get('stepName')?.invalid) {
        errors.push(`Step ${index + 1}: Step name is required`);
      }
      if (step.hasError('zeroDuration')) {
        errors.push(`Step ${index + 1}: Duration must be at least 1 minute`);
      }
    });
    return errors;
  }

  getIngredientValidationErrors(): string[] {
    const errors: string[] = [];

    this.ingredients.controls.forEach((ingredient, index) => {
      const isCustom = ingredient.get('isCustomIngredient')?.value;

      if (ingredient.get('ingredientId')?.invalid) {
        errors.push(`Ingredient ${index + 1}: Ingredient selection is required`);
      }

      // Check if custom ingredient checkbox is checked but custom name is missing
      if (isCustom) {
        const customName = ingredient.get('customIngredientName')?.value;
        if (!customName) {
          errors.push(`Ingredient ${index + 1}: Custom ingredient name is required`);
        }
      }

      if (ingredient.get('quantityPerYield')?.invalid) {
        errors.push(`Ingredient ${index + 1}: Quantity is required`);
      }
    });
    return errors;
  }
}
