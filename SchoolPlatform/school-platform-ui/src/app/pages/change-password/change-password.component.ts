import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './change-password.component.html'
})
export class ChangePasswordComponent {
  formData = {
    currentPassword: '',
    newPassword: ''
  };

  successMessage = '';
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onChangePassword(): void {
    this.authService.changePassword(this.formData).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';

        const role = localStorage.getItem('role');
        if (role === 'Director') {
          this.router.navigate(['/director-dashboard']);
        } else if (role === 'SuperAdmin') {
          this.router.navigate(['/super-admin-dashboard']);
        } else {
          this.router.navigate(['/login']);
        }
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Password change failed';
      }
    });
  }
}