export interface UserCapacityRequest {
  workingDays: string[];
  workingHoursStart: string; // Format: "HH:mm"
  workingHoursEnd: string; // Format: "HH:mm"
  maxActiveWorkHoursPerDay: number;
  numberOfOvens: number;
  ovenCapacity: number;
  numberOfMixingBowls: number;
  numberOfProofingBaskets: number;
}

export interface UserCapacityResponse {
  id: string;
  userId: string;
  workingDays: string[];
  workingHoursStart: string;
  workingHoursEnd: string;
  maxActiveWorkHoursPerDay: number;
  numberOfOvens: number;
  ovenCapacity: number;
  numberOfMixingBowls: number;
  numberOfProofingBaskets: number;
  createdDate: string;
  updatedDate: string;
}
