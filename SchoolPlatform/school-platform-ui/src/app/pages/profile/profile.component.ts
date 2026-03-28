import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.component.html'
})
export class ProfileComponent {
  formData = {
    fullName: localStorage.getItem('fullName') || '',
    phone: '',
    address: ''
  };

  successMessage = '';
  errorMessage = '';

  constructor(private authService: AuthService) {}

  onUpdateProfile(): void {
    this.authService.updateProfile(this.formData).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        localStorage.setItem('fullName', this.formData.fullName);
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Profile update failed';
      }
    });
  }
}