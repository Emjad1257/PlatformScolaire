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
    console.log('LOGIN DATA:', this.formData);

    this.authService.login(this.formData).subscribe({
      next: (response: any) => {
        console.log('LOGIN SUCCESS:', response);
        this.authService.saveSession(response);
        this.router.navigate(['/dashboard']);
      },
      error: (error: any) => {
        console.log('LOGIN ERROR:', error);
        this.errorMessage = typeof error.error === 'string'
          ? error.error
          : 'Login failed';
      }
    });
  }
}