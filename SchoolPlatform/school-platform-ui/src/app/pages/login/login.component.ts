import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  formData = {
    email: '',
    password: ''
  };

  errorMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onLogin(): void {
    this.authService.login(this.formData).subscribe({
      next: (response: any) => {
        this.authService.saveSession(response);

        if (response.mustChangePassword) {
          this.router.navigate(['/change-password']);
          return;
        }

        if (response.role === 'SuperAdmin') {
          this.router.navigate(['/super-admin-dashboard']);
        } else if (response.role === 'Director') {
          this.router.navigate(['/director-dashboard']);
        } else if (response.role === 'Teacher') {
          this.router.navigate(['/teacher-dashboard']);
        } else if (response.role === 'HeadOfDepartment') {
          this.router.navigate(['/head-department-dashboard']);
        } else {
          this.errorMessage = 'No access for this account.';
        }
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Login failed';
      }
    });
  }
}