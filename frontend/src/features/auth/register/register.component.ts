import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatRadioModule } from '@angular/material/radio';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { AuthService } from '../../../core/services/auth.service';
import { CreateUserDto, UserType } from '../../../core/models/user.model';

@Component({
  selector: 'app-register',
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
    MatRadioModule
  ],
  template: `
    <div class="register-container">
      <mat-card class="register-card">
        <mat-card-header>
          <mat-card-title>Register for BBVA Health</mat-card-title>
          <mat-card-subtitle>Join our telemedicine platform</mat-card-subtitle>
        </mat-card-header>
        
        <mat-card-content>
          <form [formGroup]="registerForm" (ngSubmit)="onSubmit()">
            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>First Name</mat-label>
                <input matInput formControlName="firstName" placeholder="Enter your first name">
                <mat-error *ngIf="registerForm.get('firstName')?.hasError('required')">
                  First name is required
                </mat-error>
              </mat-form-field>

              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Last Name</mat-label>
                <input matInput formControlName="lastName" placeholder="Enter your last name">
                <mat-error *ngIf="registerForm.get('lastName')?.hasError('required')">
                  Last name is required
                </mat-error>
              </mat-form-field>
            </div>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Email</mat-label>
              <input matInput type="email" formControlName="email" placeholder="Enter your email">
              <mat-icon matSuffix>email</mat-icon>
              <mat-error *ngIf="registerForm.get('email')?.hasError('required')">
                Email is required
              </mat-error>
              <mat-error *ngIf="registerForm.get('email')?.hasError('email')">
                Please enter a valid email
              </mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Password</mat-label>
              <input matInput [type]="hidePassword ? 'password' : 'text'" formControlName="password" placeholder="Enter your password">
              <button mat-icon-button matSuffix type="button" (click)="hidePassword = !hidePassword">
                <mat-icon>{{hidePassword ? 'visibility_off' : 'visibility'}}</mat-icon>
              </button>
              <mat-error *ngIf="registerForm.get('password')?.hasError('required')">
                Password is required
              </mat-error>
              <mat-error *ngIf="registerForm.get('password')?.hasError('minlength')">
                Password must be at least 8 characters
              </mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Phone Number</mat-label>
              <input matInput formControlName="phoneNumber" placeholder="Enter your phone number">
              <mat-icon matSuffix>phone</mat-icon>
            </mat-form-field>

            <mat-radio-group formControlName="userType" class="user-type-group">
              <mat-label class="user-type-label">I am a:</mat-label>
              <mat-radio-button value="0">Patient</mat-radio-button>
              <mat-radio-button value="1">Doctor</mat-radio-button>
            </mat-radio-group>

            <div *ngIf="registerForm.get('userType')?.value === '1'" class="doctor-fields">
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

            <button mat-raised-button color="primary" type="submit" class="full-width" [disabled]="registerForm.invalid">
              Register
            </button>
          </form>
        </mat-card-content>

        <mat-card-actions>
          <p class="login-link">
            Already have an account? 
            <a routerLink="/auth/login">Login here</a>
          </p>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
  styles: [`
    .register-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      padding: 20px;
    }
    
    .register-card {
      width: 100%;
      max-width: 500px;
      padding: 20px;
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
    
    .user-type-group {
      display: flex;
      flex-direction: column;
      margin-bottom: 20px;
    }
    
    .user-type-label {
      font-weight: 500;
      margin-bottom: 8px;
    }
    
    .doctor-fields {
      margin-top: 16px;
    }
    
    .login-link {
      text-align: center;
      margin: 20px 0;
    }
    
    .login-link a {
      color: #1976d2;
      text-decoration: none;
    }
    
    .login-link a:hover {
      text-decoration: underline;
    }
  `]
})
export class RegisterComponent {
  registerForm: FormGroup;
  hidePassword = true;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private toastr: ToastrService,
    private spinner: NgxSpinnerService
  ) {
    this.registerForm = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      phoneNumber: [''],
      userType: ['0', Validators.required],
      licenseNumber: [''],
      specialization: ['']
    });

    // Add validators for doctor fields when user type is doctor
    this.registerForm.get('userType')?.valueChanges.subscribe(value => {
      if (value === '1') {
        this.registerForm.get('licenseNumber')?.setValidators([Validators.required]);
        this.registerForm.get('specialization')?.setValidators([Validators.required]);
      } else {
        this.registerForm.get('licenseNumber')?.clearValidators();
        this.registerForm.get('specialization')?.clearValidators();
      }
      this.registerForm.get('licenseNumber')?.updateValueAndValidity();
      this.registerForm.get('specialization')?.updateValueAndValidity();
    });
  }

  onSubmit() {
    if (this.registerForm.valid) {
      this.spinner.show();
      
      const formValue = this.registerForm.value;
      const createUserDto: CreateUserDto = {
        firstName: formValue.firstName,
        lastName: formValue.lastName,
        email: formValue.email,
        password: formValue.password,
        phoneNumber: formValue.phoneNumber,
        userType: parseInt(formValue.userType) as UserType,
        licenseNumber: formValue.licenseNumber || undefined,
        specialization: formValue.specialization || undefined
      };
      
      this.authService.register(createUserDto).subscribe({
        next: (result) => {
          this.spinner.hide();
          this.toastr.success('Registration successful!');
          this.router.navigate(['/dashboard']);
        },
        error: (error) => {
          this.spinner.hide();
          this.toastr.error('Registration failed. Please try again.');
        }
      });
    }
  }
}
