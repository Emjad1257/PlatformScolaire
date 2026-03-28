import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { StudentService } from '../../services/student.service';
import { ClassRoomService } from '../../services/class-room.service';

@Component({
  selector: 'app-create-student',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './create-student.component.html'
})
export class CreateStudentComponent implements OnInit {
  form = {
    studentCode: '',
    fullName: '',
    dateOfBirth: '',
    gender: '',
    address: '',
    classRoomId: 0
  };

  classes: any[] = [];
  successMessage = '';
  errorMessage = '';

  constructor(
    private studentService: StudentService,
    private classRoomService: ClassRoomService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadClasses();
  }

  loadClasses(): void {
    this.classRoomService.getMyClasses().subscribe({
      next: (data: any[]) => {
        this.classes = data;
        console.log('CLASSES:', data);
      },
      error: (error: any) => {
        console.log('LOAD CLASSES ERROR:', error);
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Cannot load classes';
      }
    });
  }

  create(): void {
    if (!this.form.classRoomId || this.form.classRoomId === 0) {
      this.errorMessage = 'Please select a class';
      this.successMessage = '';
      return;
    }

    const payload = {
      studentCode: this.form.studentCode,
      fullName: this.form.fullName,
      dateOfBirth: this.form.dateOfBirth
        ? new Date(this.form.dateOfBirth).toISOString()
        : null,
      gender: this.form.gender || null,
      address: this.form.address || null,
      classRoomId: this.form.classRoomId
    };

    console.log('CREATE STUDENT PAYLOAD:', payload);

    this.studentService.createStudent(payload).subscribe({
      next: (response: any) => {
        console.log('CREATE STUDENT SUCCESS:', response);

        this.successMessage = response.message || 'Student created successfully';
        this.errorMessage = '';

        this.form = {
          studentCode: '',
          fullName: '',
          dateOfBirth: '',
          gender: '',
          address: '',
          classRoomId: 0
        };

        setTimeout(() => {
          this.router.navigate(['/my-students']);
        }, 700);
      },
      error: (err: any) => {
        console.log('CREATE STUDENT ERROR:', err);
        console.log('CREATE STUDENT ERROR BODY:', err.error);

        this.errorMessage =
          typeof err.error === 'string'
            ? err.error
            : 'Error creating student';
        this.successMessage = '';
      }
    });
  }
}