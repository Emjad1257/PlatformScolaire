import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-super-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, DatePipe],
  templateUrl: './super-admin-dashboard.component.html'
})
export class SuperAdminDashboardComponent implements OnInit {
  formData = {
    fullName: '',
    email: '',
    password: '',
    schoolName: '',
    country: '',
    address: '',
    academicEmail: '',
    schoolYearStartDate: '',
    schoolYearEndDate: '',
    subscriptionDurationInMonths: 12,
    subscriptionStartDate: ''
  };

  schools: any[] = [];
  successMessage = '';
  errorMessage = '';

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    this.loadSchools();
  }

  loadSchools(): void {
    this.authService.getAllSchools().subscribe({
      next: (data: any[]) => {
        this.schools = data;
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Unable to load schools';
      }
    });
  }

  onRegisterDirectorSchool(): void {
    const payload = {
      fullName: this.formData.fullName,
      email: this.formData.email,
      password: this.formData.password,
      schoolName: this.formData.schoolName,
      country: this.formData.country,
      address: this.formData.address,
      academicEmail: this.formData.academicEmail,
      schoolYearStartDate: this.formData.schoolYearStartDate,
      schoolYearEndDate: this.formData.schoolYearEndDate,
      subscriptionDurationInMonths: Number(this.formData.subscriptionDurationInMonths),
      subscriptionStartDate: this.formData.subscriptionStartDate
    };

    console.log('SUPER ADMIN PAYLOAD:', payload);

    this.authService.registerDirectorBySuperAdmin(payload).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadSchools();
      },
      error: (error: any) => {
        console.log('SUPER ADMIN ERROR BODY:', error.error);
        if (typeof error.error === 'string') {
          this.errorMessage = error.error;
        } else if (error.error?.errors) {
          this.errorMessage = JSON.stringify(error.error.errors);
        } else {
          this.errorMessage = 'Creation failed';
        }
      }
    });
  }

  onBlockSchool(schoolId: number): void {
    this.authService.blockSchool(schoolId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadSchools();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Block failed';
      }
    });
  }

  onUnblockSchool(schoolId: number): void {
    this.authService.unblockSchool(schoolId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadSchools();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Unblock failed';
      }
    });
  }

  onAcceptSchool(schoolId: number): void {
    this.authService.acceptSchool(schoolId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadSchools();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Accept failed';
      }
    });
  }

  onRejectSchool(schoolId: number): void {
    this.authService.rejectSchool(schoolId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadSchools();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Reject failed';
      }
    });
  }
}