import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { SchoolService } from '../../services/school.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './register.component.html'
})
export class RegisterComponent implements OnInit {
  formData = {
    fullName: '',
    email: '',
    password: '',
    schoolId: null as number | null,
    roleInPlatform: 'Admin'
  };

  schools: any[] = [];
  successMessage = '';
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private schoolService: SchoolService
  ) {}

  ngOnInit(): void {
    this.loadSchools();
  }

  loadSchools(): void {
    this.schoolService.getSchools().subscribe({
      next: (data: any[]) => {
        this.schools = data;
      },
      error: () => {
        this.errorMessage = 'Unable to load schools';
      }
    });
  }

  onRegister(): void {
    this.authService.register(this.formData).subscribe({
      next: (response: any) => {
        this.successMessage = response.message || 'Account created successfully';
        this.errorMessage = '';
      },
      error: (error: any) => {
        this.errorMessage = typeof error.error === 'string'
          ? error.error
          : 'Register failed';
      }
    });
  }
}