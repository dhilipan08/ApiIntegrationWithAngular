import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { CarListComponent } from './components/car-list/car-list.component';
import { authGuard } from './auth-guard';

export const routes: Routes = [
  { path: 'cars', component: CarListComponent, canActivate: [authGuard] },
  { path: 'login', component: LoginComponent },
  { path: '', redirectTo: '/login', pathMatch: 'full' }
];
