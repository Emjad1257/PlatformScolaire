import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { StudentService } from '../../services/student.service';

@Component({
  selector: 'app-my-students',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './my-students.component.html'
})
export class MyStudentsComponent implements OnInit {
  students: any[] = [];
  errorMessage = '';

  constructor(
    private studentService: StudentService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.studentService.getMyStudents().subscribe({
      next: (data: any[]) => {
        console.log('MY STUDENTS:', data);

        this.students = (data || []).map((s: any) => ({
          id: s.id ?? s.Id ?? 0,
          studentCode: s.studentCode ?? s.StudentCode ?? '',
          fullName: s.fullName ?? s.FullName ?? '',
          gender: s.gender ?? s.Gender ?? '',
          address: s.address ?? s.Address ?? '',
          className: s.className ?? s.ClassName ?? '',
          level: s.level ?? s.Level ?? '',
          schoolYear: s.schoolYear ?? s.SchoolYear ?? ''
        }));

        console.log('NORMALIZED STUDENTS:', this.students);
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        console.log('MY STUDENTS ERROR:', error);
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error loading students';
        this.cdr.detectChanges();
      }
    });
  }

  trackByStudentId(index: number, item: any): number {
    return item.id;
  }
}