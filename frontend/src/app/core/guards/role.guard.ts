import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class RoleGuard implements CanActivate {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    const expectedRoles = route.data['roles'] as string[];
    const currentUser = this.authService.getCurrentUser();
    
    if (!currentUser) {
      this.router.navigate(['/auth/login']);
      return false;
    }

    const userRole = this.getUserRoleString(currentUser.userType);
    
    if (expectedRoles && expectedRoles.includes(userRole)) {
      return true;
    } else {
      this.router.navigate(['/dashboard']);
      return false;
    }
  }

  private getUserRoleString(userType: number): string {
    switch (userType) {
      case 0: return 'Patient';
      case 1: return 'Doctor';
      case 2: return 'Admin';
      default: return 'Patient';
    }
  }
}
