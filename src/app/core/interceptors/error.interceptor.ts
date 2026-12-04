import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ToastService } from '../services/toast.service';
import { ProblemDetails } from '../models/problem-details.model';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toastService = inject(ToastService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let problemDetails: ProblemDetails | null = null;

      if (error.error && typeof error.error === 'object' && error.error.title) {
        problemDetails = error.error as ProblemDetails;
      }

      const correlationId = problemDetails?.correlationId || error.headers?.get('X-Correlation-Id') || 'N/A';

      switch (error.status) {
        case 400:
          const validationDetail = problemDetails?.errors && problemDetails.errors.length > 0
            ? problemDetails.errors.map(e => `${e.property}: ${e.error}`).join('; ')
            : problemDetails?.detail || 'Invalid request payload.';
          toastService.error(validationDetail, 'Validation Failed');
          break;

        case 401:
          toastService.warning('Your session has expired. Please sign in again.', 'Authentication Required');
          break;

        case 403:
          toastService.error('You do not have permission to execute this operation.', 'Access Forbidden');
          break;

        case 404:
          toastService.warning(problemDetails?.detail || 'The requested resource was not found.', 'Not Found');
          break;

        case 409:
          toastService.warning(problemDetails?.detail || 'A data conflict occurred.', 'Conflict');
          break;

        case 422:
          toastService.error(problemDetails?.detail || 'Domain business rule was violated.', 'Unprocessable Entity');
          break;

        case 500:
        default:
          toastService.error(
            `A server error occurred. (Ref: ${correlationId})`,
            'Internal Server Error'
          );
          break;
      }

      return throwError(() => error);
    })
  );
};
