import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ClassRoomService } from '../../services/class-room.service';

@Component({
  selector: 'app-create-class',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './create-class.component.html'
})
export class CreateClassComponent {
  formData = {
    className: '',
    level: '',
    schoolYear: ''
  };

  successMessage = '';
  errorMessage = '';

  constructor(
    private classRoomService: ClassRoomService,
    private router: Router
  ) {}

  onCreate(): void {
    this.classRoomService.createClass(this.formData).subscribe({
      next: (response: any) => {
        this.successMessage = response.message || 'Class created successfully';
        this.errorMessage = '';

        this.formData = {
          className: '',
          level: '',
          schoolYear: ''
        };

        setTimeout(() => {
          this.router.navigate(['/my-classes']);
        }, 800);
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error creating class';
      }
    });
  }
}