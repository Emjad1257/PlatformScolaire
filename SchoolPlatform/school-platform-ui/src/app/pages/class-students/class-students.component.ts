import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { StudentService } from '../../services/student.service';

@Component({
  selector: 'app-class-students',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './class-students.component.html'
})
export class ClassStudentsComponent implements OnInit {
  students: any[] = [];
  classId = 0;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private studentService: StudentService
  ) {}

  ngOnInit(): void {
    this.classId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.classId || this.classId <= 0) {
      this.errorMessage = 'Invalid class id';
      return;
    }

    this.loadStudents();
  }

  loadStudents(): void {
    this.studentService.getStudentsByClass(this.classId).subscribe({
      next: (data: any[]) => {
        this.students = data;
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error loading students';
      }
    });
  }
}