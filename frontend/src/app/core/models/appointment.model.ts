import { UserType } from './user.model';

export interface Appointment {
  id: number;
  doctorId: string;
  doctorName: string;
  doctorSpecialization: string;
  patientId: string;
  patientName: string;
  scheduledDateTime: Date;
  durationMinutes: number;
  notes?: string;
  meetingUrl?: string;
  status: AppointmentStatus;
  createdAt: Date;
  updatedAt?: Date;
}

export enum AppointmentStatus {
  Scheduled = 0,
  InProgress = 1,
  Completed = 2,
  Cancelled = 3,
  NoShow = 4
}

export interface CreateAppointmentDto {
  doctorId: string;
  patientId: string;
  scheduledDateTime: Date;
  durationMinutes: number;
  notes?: string;
}

export interface UpdateAppointmentDto {
  scheduledDateTime?: Date;
  durationMinutes?: number;
  notes?: string;
  status?: AppointmentStatus;
}
