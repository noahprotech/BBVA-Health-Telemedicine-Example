import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const toastr = inject(ToastrService);
  const authService = inject(AuthService);

  return next(req).pipe(
    catchError(error => {
      if (error.status === 401) {
        authService.logout();
        router.navigate(['/auth/login']);
        toastr.error('Session expired. Please login again.');
      } else if (error.status === 403) {
        toastr.error('Access denied. You do not have permission to perform this action.');
      } else if (error.status === 404) {
        toastr.error('Resource not found.');
      } else if (error.status >= 500) {
        toastr.error('Server error. Please try again later.');
      } else {
        const message = error.error?.message || 'An error occurred';
        toastr.error(message);
      }
      
      return throwError(() => error);
    })
  );
};
