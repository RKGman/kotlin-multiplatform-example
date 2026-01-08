import { UserCapacityRequest, UserCapacityResponse } from '../../models/capacity.model';
import { ApiResponse } from '../../models/api-response.model';

/**
 * Capacity SDK Interface
 * Matches the Kotlin SDK CapacityService API
 */
export interface ICapacitySDK {
  /**
   * Get user capacity settings
   */
  getUserCapacity(): Promise<ApiResponse<UserCapacityResponse>>;

  /**
   * Save user capacity settings
   */
  saveUserCapacity(request: UserCapacityRequest): Promise<ApiResponse<UserCapacityResponse>>;
}
