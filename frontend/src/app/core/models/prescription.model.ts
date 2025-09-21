export interface Prescription {
  id: number;
  doctorId: string;
  doctorName: string;
  patientId: string;
  patientName: string;
  appointmentId?: number;
  medicationName: string;
  dosage: string;
  instructions: string;
  quantity: number;
  refills: number;
  prescribedDate: Date;
  expiryDate?: Date;
  status: PrescriptionStatus;
  notes?: string;
  fhirMedicationRequestId?: string;
  createdAt: Date;
  updatedAt?: Date;
}

export enum PrescriptionStatus {
  Active = 0,
  Filled = 1,
  Cancelled = 2,
  Expired = 3
}

export interface CreatePrescriptionDto {
  doctorId: string;
  patientId: string;
  appointmentId?: number;
  medicationName: string;
  dosage: string;
  instructions: string;
  quantity: number;
  refills: number;
  expiryDate?: Date;
  notes?: string;
}

export interface UpdatePrescriptionDto {
  medicationName?: string;
  dosage?: string;
  instructions?: string;
  quantity?: number;
  refills?: number;
  expiryDate?: Date;
  status?: PrescriptionStatus;
  notes?: string;
}
