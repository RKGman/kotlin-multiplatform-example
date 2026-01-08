import { Product, ProductDetail, CreateProductRequest, Ingredient } from '../../models/product.model';
import { ApiResponse } from '../../models/api-response.model';

/**
 * Product SDK Interface
 * Matches the Kotlin SDK ProductService API
 */
export interface IProductSDK {
  /**
   * Get all products for the current user
   */
  getProducts(): Promise<ApiResponse<Product[]>>;

  /**
   * Search products by name or description
   */
  searchProducts(searchQuery: string): Promise<ApiResponse<Product[]>>;

  /**
   * Get products filtered by ingredient
   */
  getProductsByIngredient(ingredientId: string): Promise<ApiResponse<Product[]>>;

  /**
   * Get a specific product by ID with full details
   */
  getProductById(productId: string): Promise<ApiResponse<ProductDetail>>;

  /**
   * Create a new product
   */
  createProduct(request: CreateProductRequest): Promise<ApiResponse<Product>>;

  /**
   * Update an existing product
   */
  updateProduct(productId: string, name: string, description?: string): Promise<ApiResponse<Product>>;

  /**
   * Delete a product
   */
  deleteProduct(productId: string): Promise<ApiResponse<void>>;

  /**
   * Add an ingredient to a product
   */
  addIngredient(productId: string, ingredientId: string, quantityInGrams: number): Promise<ApiResponse<ProductDetail>>;

  /**
   * Update an ingredient in a product
   */
  updateIngredient(productId: string, ingredientId: string, quantityInGrams: number): Promise<ApiResponse<ProductDetail>>;

  /**
   * Remove an ingredient from a product
   */
  removeIngredient(productId: string, ingredientId: string): Promise<ApiResponse<ProductDetail>>;

  /**
   * Add a step to a product
   */
  addStep(productId: string, instruction: string, orderNumber: number): Promise<ApiResponse<ProductDetail>>;

  /**
   * Update a step in a product
   */
  updateStep(productId: string, stepId: string, instruction: string, orderNumber: number): Promise<ApiResponse<ProductDetail>>;

  /**
   * Remove a step from a product
   */
  removeStep(productId: string, stepId: string): Promise<ApiResponse<ProductDetail>>;

  /**
   * Get all system ingredients
   */
  getSystemIngredients(): Promise<ApiResponse<Ingredient[]>>;

  /**
   * Search system ingredients by name
   */
  searchIngredients(searchQuery: string): Promise<ApiResponse<Ingredient[]>>;

  /**
   * Get a specific ingredient by ID
   */
  getIngredientById(ingredientId: string): Promise<ApiResponse<Ingredient>>;
}
