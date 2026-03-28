import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule, JsonPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DepartmentService } from '../../services/department.service';
import { ClassRoomService } from '../../services/class-room.service';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-head-department-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, JsonPipe],
  templateUrl: './head-department-dashboard.component.html'
})
export class HeadDepartmentDashboardComponent implements OnInit {
  teachers: any[] = [];
  classes: any[] = [];

  successMessage = '';
  errorMessage = '';
  fullName = localStorage.getItem('fullName');
  role = localStorage.getItem('role');
  schoolId = localStorage.getItem('schoolId');

  assignForm = {
    teacherId: '',
    classRoomId: 0,
    isPrimary: false
  };

  constructor(
    private departmentService: DepartmentService,
    private classRoomService: ClassRoomService,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadTeachers();
    this.loadClasses();
  }

  loadTeachers(): void {
    this.departmentService.getTeachers().subscribe({
      next: (data: any[]) => {
        this.teachers = data.map((t: any) => ({
          id: t.id ?? t.Id ?? '',
          fullName: t.fullName ?? t.FullName ?? '',
          email: t.email ?? t.Email ?? '',
          subject: t.subject ?? t.Subject ?? '',
          canAddStudent: t.canAddStudent ?? t.CanAddStudent ?? false,
          canCreateClass: t.canCreateClass ?? t.CanCreateClass ?? false,
          schoolId: t.schoolId ?? t.SchoolId ?? null
        }));
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Unable to load teachers';
      }
    });
  }

  loadClasses(): void {
    this.classRoomService.getAllBySchool().subscribe({
      next: (data: any[]) => {
        this.classes = data;
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Unable to load classes';
      }
    });
  }

  grantPermission(teacherId: string): void {
    this.departmentService.grantAddStudentPermission(teacherId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadTeachers();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error granting add-student permission';
      }
    });
  }

  removePermission(teacherId: string): void {
    this.departmentService.removeAddStudentPermission(teacherId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadTeachers();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error removing add-student permission';
      }
    });
  }

  grantCreateClass(teacherId: string): void {
    this.departmentService.grantCreateClassPermission(teacherId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadTeachers();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error granting create-class permission';
      }
    });
  }

  removeCreateClass(teacherId: string): void {
    this.departmentService.removeCreateClassPermission(teacherId).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.loadTeachers();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error removing create-class permission';
      }
    });
  }

  assignTeacherToClass(): void {
    if (!this.assignForm.teacherId || !this.assignForm.classRoomId) {
      this.errorMessage = 'Please select teacher and class';
      return;
    }

    this.departmentService.assignTeacherToClass(this.assignForm).subscribe({
      next: (response: any) => {
        this.successMessage = response.message;
        this.errorMessage = '';
        this.assignForm = {
          teacherId: '',
          classRoomId: 0,
          isPrimary: false
        };
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error linking teacher to class';
      }
    });
  }

  removeTeacherFromClass(): void {
    if (!this.assignForm.teacherId || !this.assignForm.classRoomId) {
      this.errorMessage = 'Please select teacher and class';
      return;
    }

    this.departmentService
      .removeTeacherFromClass(this.assignForm.classRoomId, this.assignForm.teacherId)
      .subscribe({
        next: (response: any) => {
          this.successMessage = response.message;
          this.errorMessage = '';
        },
        error: (error: any) => {
          this.errorMessage =
            typeof error.error === 'string'
              ? error.error
              : 'Error removing teacher from class';
        }
      });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}