import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ObservationService } from '../../services/observation.service';

@Component({
  selector: 'app-student-observation',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './student-observation.component.html'
})
export class StudentObservationComponent implements OnInit {
  studentId = 0;
  observations: any[] = [];
  successMessage = '';
  errorMessage = '';

  formData = {
    behavior: '',
    motivation: '',
    academicPerformance: '',
    notes: ''
  };

  constructor(
    private route: ActivatedRoute,
    private observationService: ObservationService
  ) {}

  ngOnInit(): void {
    this.studentId = Number(this.route.snapshot.paramMap.get('studentId'));
    this.loadObservations();
  }

  loadObservations(): void {
    this.observationService.getStudentObservations(this.studentId).subscribe({
      next: (data: any[]) => {
        this.observations = data;
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error loading observations';
      }
    });
  }

  onSave(): void {
    const payload = {
      studentId: this.studentId,
      behavior: this.formData.behavior,
      motivation: this.formData.motivation,
      academicPerformance: this.formData.academicPerformance,
      notes: this.formData.notes
    };

    this.observationService.createObservation(payload).subscribe({
      next: (response: any) => {
        this.successMessage = response.message || 'Observation saved successfully';
        this.errorMessage = '';

        this.formData = {
          behavior: '',
          motivation: '',
          academicPerformance: '',
          notes: ''
        };

        this.loadObservations();
      },
      error: (error: any) => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error saving observation';
      }
    });
  }
}