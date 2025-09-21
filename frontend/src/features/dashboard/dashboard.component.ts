import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatChipsModule } from '@angular/material/chips';
import { MatListModule } from '@angular/material/list';
import { MatDividerModule } from '@angular/material/divider';
import { AuthService } from '../../core/services/auth.service';
import { AppointmentService } from '../../core/services/appointment.service';
import { PrescriptionService } from '../../core/services/prescription.service';
import { User, UserType } from '../../core/models/user.model';
import { Appointment, AppointmentStatus } from '../../core/models/appointment.model';
import { Prescription, PrescriptionStatus } from '../../core/models/prescription.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatGridListModule,
    MatChipsModule,
    MatListModule,
    MatDividerModule
  ],
  template: `
    <div class="dashboard-container">
      <div class="welcome-section">
        <h1>Welcome back, {{ currentUser?.firstName }}!</h1>
        <p class="user-type">{{ getUserTypeString(currentUser?.userType) }}</p>
      </div>

      <div class="stats-grid">
        <mat-card class="stat-card">
          <mat-card-content>
            <div class="stat-content">
              <mat-icon class="stat-icon">event</mat-icon>
              <div class="stat-info">
                <h3>{{ upcomingAppointments.length }}</h3>
                <p>Upcoming Appointments</p>
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="stat-card">
          <mat-card-content>
            <div class="stat-content">
              <mat-icon class="stat-icon">medication</mat-icon>
              <div class="stat-info">
                <h3>{{ activePrescriptions.length }}</h3>
                <p>Active Prescriptions</p>
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="stat-card">
          <mat-card-content>
            <div class="stat-content">
              <mat-icon class="stat-icon">videocam</mat-icon>
              <div class="stat-info">
                <h3>{{ todayAppointments.length }}</h3>
                <p>Today's Appointments</p>
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="stat-card">
          <mat-card-content>
            <div class="stat-content">
              <mat-icon class="stat-icon">schedule</mat-icon>
              <div class="stat-info">
                <h3>{{ totalAppointments }}</h3>
                <p>Total Appointments</p>
              </div>
            </div>
          </mat-card-content>
        </mat-card>
      </div>

      <div class="content-grid">
        <mat-card class="appointments-card">
          <mat-card-header>
            <mat-card-title>Upcoming Appointments</mat-card-title>
            <mat-card-subtitle>Your next scheduled consultations</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <mat-list *ngIf="upcomingAppointments.length > 0; else noAppointments">
              <mat-list-item *ngFor="let appointment of upcomingAppointments" class="appointment-item">
                <mat-icon matListItemIcon>event</mat-icon>
                <div matListItemTitle>{{ appointment.doctorName || appointment.patientName }}</div>
                <div matListItemLine>{{ appointment.scheduledDateTime | date:'medium' }}</div>
                <mat-chip [class]="'status-' + appointment.status">{{ getStatusString(appointment.status) }}</mat-chip>
                <button mat-icon-button (click)="joinAppointment(appointment)" *ngIf="appointment.status === AppointmentStatus.Scheduled">
                  <mat-icon>videocam</mat-icon>
                </button>
              </mat-list-item>
            </mat-list>
            <ng-template #noAppointments>
              <p class="no-data">No upcoming appointments</p>
            </ng-template>
          </mat-card-content>
          <mat-card-actions>
            <button mat-button (click)="goToAppointments()">View All</button>
          </mat-card-actions>
        </mat-card>

        <mat-card class="prescriptions-card">
          <mat-card-header>
            <mat-card-title>Recent Prescriptions</mat-card-title>
            <mat-card-subtitle>Your latest medication orders</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <mat-list *ngIf="recentPrescriptions.length > 0; else noPrescriptions">
              <mat-list-item *ngFor="let prescription of recentPrescriptions" class="prescription-item">
                <mat-icon matListItemIcon>medication</mat-icon>
                <div matListItemTitle>{{ prescription.medicationName }}</div>
                <div matListItemLine>{{ prescription.dosage }} - {{ prescription.instructions }}</div>
                <mat-chip [class]="'status-' + prescription.status">{{ getPrescriptionStatusString(prescription.status) }}</mat-chip>
              </mat-list-item>
            </mat-list>
            <ng-template #noPrescriptions>
              <p class="no-data">No recent prescriptions</p>
            </ng-template>
          </mat-card-content>
          <mat-card-actions>
            <button mat-button (click)="goToPrescriptions()">View All</button>
          </mat-card-actions>
        </mat-card>
      </div>

      <div class="quick-actions">
        <h2>Quick Actions</h2>
        <div class="action-buttons">
          <button mat-raised-button color="primary" (click)="goToAppointments()">
            <mat-icon>event</mat-icon>
            Schedule Appointment
          </button>
          <button mat-raised-button color="accent" (click)="goToPrescriptions()">
            <mat-icon>medication</mat-icon>
            View Prescriptions
          </button>
          <button mat-raised-button (click)="goToProfile()">
            <mat-icon>person</mat-icon>
            Update Profile
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-container {
      padding: 20px;
      max-width: 1200px;
      margin: 0 auto;
    }
    
    .welcome-section {
      margin-bottom: 30px;
    }
    
    .welcome-section h1 {
      margin: 0 0 8px 0;
      color: #1976d2;
    }
    
    .user-type {
      margin: 0;
      color: #666;
      font-size: 1.1rem;
    }
    
    .stats-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 20px;
      margin-bottom: 30px;
    }
    
    .stat-card {
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
    }
    
    .stat-content {
      display: flex;
      align-items: center;
      gap: 16px;
    }
    
    .stat-icon {
      font-size: 2.5rem;
      width: 2.5rem;
      height: 2.5rem;
    }
    
    .stat-info h3 {
      margin: 0;
      font-size: 2rem;
      font-weight: 500;
    }
    
    .stat-info p {
      margin: 4px 0 0 0;
      opacity: 0.9;
    }
    
    .content-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 20px;
      margin-bottom: 30px;
    }
    
    .appointment-item, .prescription-item {
      border-bottom: 1px solid #eee;
    }
    
    .appointment-item:last-child, .prescription-item:last-child {
      border-bottom: none;
    }
    
    .no-data {
      text-align: center;
      color: #666;
      font-style: italic;
      padding: 20px;
    }
    
    .quick-actions {
      margin-top: 30px;
    }
    
    .quick-actions h2 {
      margin-bottom: 20px;
      color: #333;
    }
    
    .action-buttons {
      display: flex;
      gap: 16px;
      flex-wrap: wrap;
    }
    
    .action-buttons button {
      display: flex;
      align-items: center;
      gap: 8px;
    }
    
    .status-0 { background-color: #ff9800; color: white; }
    .status-1 { background-color: #2196f3; color: white; }
    .status-2 { background-color: #4caf50; color: white; }
    .status-3 { background-color: #f44336; color: white; }
    
    @media (max-width: 768px) {
      .content-grid {
        grid-template-columns: 1fr;
      }
      
      .action-buttons {
        flex-direction: column;
      }
    }
  `]
})
export class DashboardComponent implements OnInit {
  currentUser: User | null = null;
  upcomingAppointments: Appointment[] = [];
  recentPrescriptions: Prescription[] = [];
  todayAppointments: Appointment[] = [];
  activePrescriptions: Prescription[] = [];
  totalAppointments = 0;

  UserType = UserType;
  AppointmentStatus = AppointmentStatus;
  PrescriptionStatus = PrescriptionStatus;

  constructor(
    private authService: AuthService,
    private appointmentService: AppointmentService,
    private prescriptionService: PrescriptionService,
    private router: Router
  ) {}

  ngOnInit() {
    this.currentUser = this.authService.getCurrentUser();
    this.loadDashboardData();
  }

  loadDashboardData() {
    if (!this.currentUser) return;

    const today = new Date();
    const tomorrow = new Date(today);
    tomorrow.setDate(tomorrow.getDate() + 1);

    // Load appointments
    this.appointmentService.getAppointments(
      this.currentUser.userType === UserType.Doctor ? this.currentUser.id : undefined,
      this.currentUser.userType === UserType.Patient ? this.currentUser.id : undefined
    ).subscribe(appointments => {
      this.totalAppointments = appointments.length;
      this.upcomingAppointments = appointments
        .filter(a => a.scheduledDateTime > today && a.status === AppointmentStatus.Scheduled)
        .slice(0, 5);
      this.todayAppointments = appointments
        .filter(a => {
          const appointmentDate = new Date(a.scheduledDateTime);
          return appointmentDate.toDateString() === today.toDateString();
        });
    });

    // Load prescriptions
    this.prescriptionService.getPrescriptions(
      this.currentUser.userType === UserType.Doctor ? this.currentUser.id : undefined,
      this.currentUser.userType === UserType.Patient ? this.currentUser.id : undefined
    ).subscribe(prescriptions => {
      this.activePrescriptions = prescriptions.filter(p => p.status === PrescriptionStatus.Active);
      this.recentPrescriptions = prescriptions
        .sort((a, b) => new Date(b.prescribedDate).getTime() - new Date(a.prescribedDate).getTime())
        .slice(0, 5);
    });
  }

  getUserTypeString(userType?: UserType): string {
    switch (userType) {
      case UserType.Doctor: return 'Doctor';
      case UserType.Patient: return 'Patient';
      case UserType.Admin: return 'Administrator';
      default: return 'User';
    }
  }

  getStatusString(status: AppointmentStatus): string {
    switch (status) {
      case AppointmentStatus.Scheduled: return 'Scheduled';
      case AppointmentStatus.InProgress: return 'In Progress';
      case AppointmentStatus.Completed: return 'Completed';
      case AppointmentStatus.Cancelled: return 'Cancelled';
      case AppointmentStatus.NoShow: return 'No Show';
      default: return 'Unknown';
    }
  }

  getPrescriptionStatusString(status: PrescriptionStatus): string {
    switch (status) {
      case PrescriptionStatus.Active: return 'Active';
      case PrescriptionStatus.Filled: return 'Filled';
      case PrescriptionStatus.Cancelled: return 'Cancelled';
      case PrescriptionStatus.Expired: return 'Expired';
      default: return 'Unknown';
    }
  }

  joinAppointment(appointment: Appointment) {
    this.router.navigate(['/video-call', appointment.id]);
  }

  goToAppointments() {
    this.router.navigate(['/appointments']);
  }

  goToPrescriptions() {
    this.router.navigate(['/prescriptions']);
  }

  goToProfile() {
    this.router.navigate(['/profile']);
  }
}
