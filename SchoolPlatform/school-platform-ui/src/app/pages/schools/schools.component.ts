import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SchoolService } from '../../services/school.service';

@Component({
  selector: 'app-schools',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './schools.component.html'
})
export class SchoolsComponent implements OnInit {
  schools: any[] = [];

  newSchool = {
    schoolName: '',
    country: '',
    address: '',
    subscriptionDurationInMonths: 12,
    subscriptionStartDate: '',
    isActive: true
  };

  constructor(private schoolService: SchoolService) {}

  ngOnInit(): void {
    this.loadSchools();
  }

  loadSchools(): void {
    this.schoolService.getSchools().subscribe({
      next: (data: any[]) => {
        this.schools = data;
      }
    });
  }

  createSchool(): void {
    this.schoolService.createSchool(this.newSchool).subscribe({
      next: () => {
        this.loadSchools();
        this.newSchool = {
          schoolName: '',
          country: '',
          address: '',
          subscriptionDurationInMonths: 12,
          subscriptionStartDate: '',
          isActive: true
        };
      }
    });
  }
}