import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { SchoolService } from '../../services/school.service';

@Component({
  selector: 'app-teacher-register',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './teacher-register.component.html'
})
export class TeacherRegisterComponent implements OnInit {
  formData = {
    fullName: '',
    email: '',
    password: '',
    phone: '',
    subject: '',
    dateOfBirth: '',
    gender: '',
    address: '',
    schoolId: null as number | null,
    roleInPlatform: 'Teacher'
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
      error: (error: any) => {
        console.log('LOAD SCHOOLS ERROR:', error);
        this.errorMessage = 'Unable to load schools';
      }
    });
  }

  onRegisterTeacher(): void {
    const payload = {
      fullName: this.formData.fullName,
      email: this.formData.email,
      password: this.formData.password,
      phone: this.formData.phone || null,
      subject: this.formData.subject || null,
      dateOfBirth: this.formData.dateOfBirth ? this.formData.dateOfBirth : null,
      gender: this.formData.gender || null,
      address: this.formData.address || null,
      schoolId: this.formData.schoolId,
      roleInPlatform: this.formData.roleInPlatform
    };

    console.log('REGISTER TEACHER PAYLOAD:', payload);

    this.authService.registerTeacher(payload).subscribe({
      next: (response: any) => {
        console.log('REGISTER SUCCESS:', response);
        this.successMessage = response.message || 'Teacher registered successfully';
        this.errorMessage = '';
      },
      error: (error: any) => {
        console.log('REGISTER ERROR FULL:', error);
        console.log('REGISTER ERROR BODY:', error.error);
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : JSON.stringify(error.error);
      }
    });
  }
}