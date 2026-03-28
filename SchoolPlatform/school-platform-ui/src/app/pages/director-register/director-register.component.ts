import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-director-register',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './director-register.component.html'
})
export class DirectorRegisterComponent {
  formData = {
    fullName: '',
    email: '',
    password: '',
    schoolName: '',
    country: '',
    address: '',
    subscriptionDurationInMonths: 12,
    subscriptionStartDate: ''
  };

  successMessage = '';
  errorMessage = '';

  constructor(private authService: AuthService) {}

 onRegisterDirector(): void {
  const payload = {
    fullName: this.formData.fullName,
    email: this.formData.email,
    password: this.formData.password,
    schoolName: this.formData.schoolName,
    country: this.formData.country,
    address: this.formData.address,
    subscriptionDurationInMonths: Number(this.formData.subscriptionDurationInMonths),
    subscriptionStartDate: this.formData.subscriptionStartDate
      ? new Date(this.formData.subscriptionStartDate).toISOString()
      : null
  };

  console.log('DIRECTOR PAYLOAD:', payload);

  this.authService.registerDirector(payload).subscribe({
    next: (response: any) => {
      console.log('DIRECTOR REGISTER SUCCESS:', response);
      this.successMessage = response.message || 'Director registered successfully';
      this.errorMessage = '';
    },
    error: (error: any) => {
      console.log('DIRECTOR REGISTER ERROR FULL:', error);
      console.log('DIRECTOR REGISTER ERROR BODY:', error.error);

      if (error.error?.errors) {
        this.errorMessage = JSON.stringify(error.error.errors);
      } else {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Director registration failed';
      }
    }
  });
}
}