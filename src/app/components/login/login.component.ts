import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  message: string = '';
  
  user: User = {
    userName: '',
    email: ''
  };

  constructor(private authService: AuthService, private router: Router) {}

  loginUser() {
    this.authService.login(this.user).subscribe({
      next: (res) => {
        console.log('logged in:', res);
        this.router.navigate(['/cars']);
      },
      error: (err: any) => {
        console.error(err);
        this.message = 'Login failed';
      }
    });
  }
}