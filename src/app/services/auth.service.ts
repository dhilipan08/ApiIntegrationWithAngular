// import { Injectable } from '@angular/core';
// import { HttpClient } from '@angular/common/http';
// import { Observable } from 'rxjs';
// import { tap } from 'rxjs/operators';
// import { User } from '../models/user.model';

// @Injectable({
//   providedIn: 'root'
// })
// export class AuthService {
//   private apiUrl = 'https://localhost:7167/api/Token';

//   constructor(private http: HttpClient) { }

//   login(user: User): Observable<any> {
//     return this.http.post<any>(this.apiUrl, {
//       email: user.email,
//       userName: user.userName
//     }).pipe(
//       tap((response) => {
//         if (typeof window !== 'undefined' && window.localStorage) {
//           localStorage.setItem('authToken', response.token);
//           localStorage.setItem('Role', response.role);
//         }
//       })
//     );
//   }

//   isLoggedIn(): boolean {
//     if (typeof window !== 'undefined' && window.localStorage) {
//       return !!localStorage.getItem('authToken');
//     }
//     return false;
//   }

//   getRole(): string | null {
//     if (typeof window !== 'undefined' && window.localStorage) {
//       return localStorage.getItem('Role');
//     }
//     return null;
//   }

//   getUserRole(): string | null {
//     return this.getRole();
//   }

//   isAdmin(): boolean {
//     const role = this.getRole();
//     return role === 'Admin';
//   }

//   logout(): void {
//     if (typeof window !== 'undefined' && window.localStorage) {
//       localStorage.removeItem('authToken');
//       localStorage.removeItem('Role');
//     }
//   }
// }

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { User } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7167/api/Token';

  constructor(private http: HttpClient) {}

  // 🔹 Login and store token + role
  login(user: User): Observable<any> {
    return this.http.post<any>(this.apiUrl, {
      email: user.email,
      userName: user.userName
    }).pipe(
      tap((response) => {
        // store values safely in localStorage
        localStorage.setItem('authToken', response.token);
        localStorage.setItem('userRole', response.role);
      })
    );
  }

  // 🔹 Check login status
  isLoggedIn(): boolean {
    return !!localStorage.getItem('authToken');
  }

  // 🔹 Get current user role
  getRole(): string | null {
    return localStorage.getItem('userRole');
  }

  // 🔹 Check if current user is Admin
  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  // 🔹 Logout (clear data)
  logout(): void {
    localStorage.removeItem('authToken');
    localStorage.removeItem('userRole');
  }
}
