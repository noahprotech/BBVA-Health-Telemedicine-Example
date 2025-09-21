import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatDividerModule } from '@angular/material/divider';
import { MatChipsModule } from '@angular/material/chips';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { AuthService } from '../../core/services/auth.service';
import { User, UserType } from '../../core/models/user.model';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
    MatDividerModule,
    MatChipsModule
  ],
  template: `
    <div class="profile-container">
      <mat-card class="profile-card">
        <mat-card-header>
          <mat-card-title>Profile Information</mat-card-title>
          <mat-card-subtitle>Manage your account details</mat-card-subtitle>
        </mat-card-header>
        
        <mat-card-content>
          <form [formGroup]="profileForm" (ngSubmit)="onSubmit()">
            <div class="form-section">
              <h3>Personal Information</h3>
              <div class="form-row">
                <mat-form-field appearance="outline" class="half-width">
                  <mat-label>First Name</mat-label>
                  <input matInput formControlName="firstName" placeholder="Enter your first name">
                  <mat-error *ngIf="profileForm.get('firstName')?.hasError('required')">
                    First name is required
                  </mat-error>
                </mat-form-field>

                <mat-form-field appearance="outline" class="half-width">
                  <mat-label>Last Name</mat-label>
                  <input matInput formControlName="lastName" placeholder="Enter your last name">
                  <mat-error *ngIf="profileForm.get('lastName')?.hasError('required')">
                    Last name is required
                  </mat-error>
                </mat-form-field>
              </div>

              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Email</mat-label>
                <input matInput type="email" formControlName="email" placeholder="Enter your email" readonly>
                <mat-icon matSuffix>email</mat-icon>
                <mat-hint>Email cannot be changed</mat-hint>
              </mat-form-field>

              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Phone Number</mat-label>
                <input matInput formControlName="phoneNumber" placeholder="Enter your phone number">
                <mat-icon matSuffix>phone</mat-icon>
              </mat-form-field>
            </div>

            <mat-divider></mat-divider>

            <div class="form-section" *ngIf="currentUser?.userType === UserType.Doctor">
              <h3>Professional Information</h3>
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>License Number</mat-label>
                <input matInput formControlName="licenseNumber" placeholder="Enter your medical license number">
                <mat-icon matSuffix>badge</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Specialization</mat-label>
                <mat-select formControlName="specialization">
                  <mat-option value="General Practice">General Practice</mat-option>
                  <mat-option value="Cardiology">Cardiology</mat-option>
                  <mat-option value="Dermatology">Dermatology</mat-option>
                  <mat-option value="Pediatrics">Pediatrics</mat-option>
                  <mat-option value="Psychiatry">Psychiatry</mat-option>
                  <mat-option value="Other">Other</mat-option>
                </mat-select>
              </mat-form-field>
            </div>

            <mat-divider></mat-divider>

            <div class="form-section">
              <h3>Account Information</h3>
              <div class="account-info">
                <div class="info-item">
                  <mat-icon>person</mat-icon>
                  <div class="info-content">
                    <span class="info-label">User Type</span>
                    <mat-chip [class]="'user-type-' + getUserTypeString(currentUser?.userType).toLowerCase()">
                      {{ getUserTypeString(currentUser?.userType) }}
                    </mat-chip>
                  </div>
                </div>
                
                <div class="info-item">
                  <mat-icon>calendar_today</mat-icon>
                  <div class="info-content">
                    <span class="info-label">Member Since</span>
                    <span class="info-value">{{ currentUser?.createdAt | date:'medium' }}</span>
                  </div>
                </div>
                
                <div class="info-item" *ngIf="currentUser?.lastLoginAt">
                  <mat-icon>login</mat-icon>
                  <div class="info-content">
                    <span class="info-label">Last Login</span>
                    <span class="info-value">{{ currentUser?.lastLoginAt | date:'medium' }}</span>
                  </div>
                </div>
              </div>
            </div>

            <div class="form-actions">
              <button mat-raised-button color="primary" type="submit" [disabled]="profileForm.invalid">
                <mat-icon>save</mat-icon>
                Save Changes
              </button>
              <button mat-button type="button" (click)="resetForm()">
                <mat-icon>refresh</mat-icon>
                Reset
              </button>
            </div>
          </form>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .profile-container {
      padding: 20px;
      max-width: 800px;
      margin: 0 auto;
    }
    
    .profile-card {
      padding: 20px;
    }
    
    .form-section {
      margin-bottom: 24px;
    }
    
    .form-section h3 {
      margin: 0 0 16px 0;
      color: #1976d2;
      font-size: 1.2rem;
    }
    
    .form-row {
      display: flex;
      gap: 16px;
    }
    
    .half-width {
      flex: 1;
    }
    
    .full-width {
      width: 100%;
      margin-bottom: 16px;
    }
    
    .account-info {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }
    
    .info-item {
      display: flex;
      align-items: center;
      gap: 16px;
      padding: 12px;
      background: #f5f5f5;
      border-radius: 8px;
    }
    
    .info-item mat-icon {
      color: #666;
    }
    
    .info-content {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }
    
    .info-label {
      font-size: 0.9rem;
      color: #666;
      font-weight: 500;
    }
    
    .info-value {
      font-size: 1rem;
      color: #333;
    }
    
    .form-actions {
      display: flex;
      gap: 16px;
      margin-top: 24px;
    }
    
    .form-actions button {
      display: flex;
      align-items: center;
      gap: 8px;
    }
    
    .user-type-doctor {
      background-color: #1976d2;
      color: white;
    }
    
    .user-type-patient {
      background-color: #4caf50;
      color: white;
    }
    
    .user-type-admin {
      background-color: #ff9800;
      color: white;
    }
    
    @media (max-width: 768px) {
      .form-row {
        flex-direction: column;
      }
      
      .form-actions {
        flex-direction: column;
      }
    }
  `]
})
export class ProfileComponent implements OnInit {
  profileForm: FormGroup;
  currentUser: User | null = null;

  UserType = UserType;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private toastr: ToastrService,
    private spinner: NgxSpinnerService
  ) {
    this.profileForm = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: [''],
      licenseNumber: [''],
      specialization: ['']
    });
  }

  ngOnInit() {
    this.currentUser = this.authService.getCurrentUser();
    if (this.currentUser) {
      this.loadUserData();
    }
  }

  loadUserData() {
    if (!this.currentUser) return;

    this.profileForm.patchValue({
      firstName: this.currentUser.firstName,
      lastName: this.currentUser.lastName,
      email: this.currentUser.email,
      phoneNumber: this.currentUser.phoneNumber || '',
      licenseNumber: this.currentUser.licenseNumber || '',
      specialization: this.currentUser.specialization || ''
    });
  }

  onSubmit() {
    if (this.profileForm.valid && this.currentUser) {
      this.spinner.show();
      
      // In a real implementation, you would call the API to update the user
      // For now, we'll just show a success message
      setTimeout(() => {
        this.spinner.hide();
        this.toastr.success('Profile updated successfully!');
      }, 1000);
    }
  }

  resetForm() {
    this.loadUserData();
  }

  getUserTypeString(userType?: UserType): string {
    switch (userType) {
      case UserType.Doctor: return 'Doctor';
      case UserType.Patient: return 'Patient';
      case UserType.Admin: return 'Administrator';
      default: return 'User';
    }
  }
}
