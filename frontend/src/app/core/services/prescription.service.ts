import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Prescription, CreatePrescriptionDto, UpdatePrescriptionDto } from '../models/prescription.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PrescriptionService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getPrescriptions(doctorId?: string, patientId?: string, appointmentId?: number): Observable<Prescription[]> {
    let params = new HttpParams();
    if (doctorId) params = params.set('doctorId', doctorId);
    if (patientId) params = params.set('patientId', patientId);
    if (appointmentId) params = params.set('appointmentId', appointmentId.toString());

    return this.http.get<Prescription[]>(`${this.apiUrl}/prescriptions`, { params });
  }

  getPrescription(id: number): Observable<Prescription> {
    return this.http.get<Prescription>(`${this.apiUrl}/prescriptions/${id}`);
  }

  createPrescription(prescription: CreatePrescriptionDto): Observable<Prescription> {
    return this.http.post<Prescription>(`${this.apiUrl}/prescriptions`, prescription);
  }

  updatePrescription(id: number, prescription: UpdatePrescriptionDto): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/prescriptions/${id}`, prescription);
  }

  deletePrescription(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/prescriptions/${id}`);
  }
}
