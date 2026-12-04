import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export const apiBaseUrlInterceptor: HttpInterceptorFn = (req, next) => {
  let url = req.url;

  // Sanitize any accidental duplicated /api/v1
  if (url.includes('/api/v1/api/v1')) {
    url = url.replace('/api/v1/api/v1', '/api/v1');
  }

  // If already absolute URL, proceed with sanitized url
  if (url.startsWith('http://') || url.startsWith('https://')) {
    if (url !== req.url) {
      return next(req.clone({ url }));
    }
    return next(req);
  }

  // Prepend backend API origin if request targets /api/ or api/
  if (url.startsWith('/api/') || url.startsWith('api/')) {
    const backendOrigin = environment.apiUrl.replace(/\/api\/v1\/?$/, '');
    const cleanUrl = url.startsWith('/') ? url : `/${url}`;
    const targetUrl = `${backendOrigin}${cleanUrl}`;
    return next(req.clone({ url: targetUrl }));
  }

  return next(req);
};
