export interface Product {
  productId: string;
  productName: string;
  description?: string;
  category: string;
  yieldDescription?: string;
  defaultBatchCapacity: number;
  isSystemTemplate: boolean;
  isActive: boolean;
  createdDate: Date;
  updatedDate: Date;
  activeOrderCount: number;
}

export interface ProductDetail extends Product {
  steps: ProductStep[];
  ingredients: ProductIngredient[];
}

export interface ProductStep {
  stepId?: string;
  stepOrder: number;
  stepName: string;
  durationHours: number;
  durationMinutes: number;
  isActiveWork: boolean;
  temperatureMin?: number;
  temperatureMax?: number;
  equipmentNeeded?: string;
  equipmentCapacity?: number;
  instructions?: string;
}

export interface Ingredient {
  id: string;
  ingredientName: string;
  category: string;
  defaultUnit: string;
}

export interface ProductIngredient {
  ingredientId: string;
  ingredientName: string;
  customIngredientName?: string;
  quantityPerYield: number;
  unit: string;
  bakersPercentage?: number;
  category: string;
  sortOrder: number;
  isKeyIngredient: boolean;
  notes?: string;
}

export interface CreateProductRequest {
  productName: string;
  description?: string;
  category: string;
  yieldDescription?: string;
  defaultBatchCapacity: number;
  steps: CreateProductStepRequest[];
  ingredients: CreateProductIngredientRequest[];
}

export interface CreateProductStepRequest {
  stepOrder: number;
  stepName: string;
  durationHours: number;
  durationMinutes: number;
  isActiveWork: boolean;
  temperatureMin?: number;
  temperatureMax?: number;
  equipmentNeeded?: string;
  equipmentCapacity?: number;
  instructions?: string;
}

export interface CreateProductIngredientRequest {
  ingredientId: string;
  customIngredientName?: string;
  quantityPerYield: number;
  unit: string;
  bakersPercentage?: number;
  category: string;
  sortOrder: number;
  isKeyIngredient: boolean;
  notes?: string;
}
