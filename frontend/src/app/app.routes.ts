import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';
import { RoleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.authRoutes)
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'appointments',
    loadChildren: () => import('./features/appointments/appointments.routes').then(m => m.appointmentRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'prescriptions',
    loadChildren: () => import('./features/prescriptions/prescriptions.routes').then(m => m.prescriptionRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'video-call/:appointmentId',
    loadComponent: () => import('./features/video-call/video-call.component').then(m => m.VideoCallComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'chat/:userId',
    loadComponent: () => import('./features/chat/chat.component').then(m => m.ChatComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'profile',
    loadComponent: () => import('./features/profile/profile.component').then(m => m.ProfileComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'admin',
    loadChildren: () => import('./features/admin/admin.routes').then(m => m.adminRoutes),
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: '**',
    redirectTo: '/dashboard'
  }
];
