import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CorrelationIdService } from '../services/correlation-id.service';

export const correlationIdInterceptor: HttpInterceptorFn = (req, next) => {
  const correlationIdService = inject(CorrelationIdService);
  const correlationId = req.headers.get('X-Correlation-Id') || correlationIdService.generateCorrelationId();

  const cloned = req.clone({
    setHeaders: {
      'X-Correlation-Id': correlationId
    }
  });

  return next(cloned);
};
