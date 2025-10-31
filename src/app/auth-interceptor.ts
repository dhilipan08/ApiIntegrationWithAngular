// import { HttpInterceptorFn } from '@angular/common/http';

// export const authInterceptor: HttpInterceptorFn = (req, next) => {
//   // Skip adding token for login requests
//   if (req.url.includes('/Token')) {
//     return next(req);
//   }
  
//   const token = (typeof window !== 'undefined' && window.localStorage) ? localStorage.getItem('authToken') : null;
//   const authReq = token ? req.clone({
//     setHeaders: {
//       Authorization: `Bearer ${token}`
//     }
//   }) : req;
//   return next(authReq);
// };
import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  if (req.url.includes('/Token')) {
    return next(req);
  }

  const token = localStorage.getItem('authToken');

  const authReq = token
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      })
    : req;

  return next(authReq);
};
