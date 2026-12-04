import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { TenantContextService } from '../services/tenant-context.service';

export const tenantHeaderInterceptor: HttpInterceptorFn = (req, next) => {
  const tenantContextService = inject(TenantContextService);
  const tenantId = tenantContextService.currentTenantId();

  if (tenantId && !req.headers.has('X-Tenant-Id')) {
    const cloned = req.clone({
      setHeaders: {
        'X-Tenant-Id': tenantId
      }
    });
    return next(cloned);
  }

  return next(req);
};
