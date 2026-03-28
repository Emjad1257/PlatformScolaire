import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-director-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './director-dashboard.component.html'
})
export class DirectorDashboardComponent implements OnInit {
  fullName = '';
  schoolId = '';
  schoolAccepted = false;
  subscriptionEndDate = '';
  academicEmail = '';

  ngOnInit(): void {
    if (typeof window !== 'undefined' && window.localStorage) {
      this.fullName = localStorage.getItem('fullName') || '';
      this.schoolId = localStorage.getItem('schoolId') || '';
      this.schoolAccepted = localStorage.getItem('schoolAccepted') === 'true';
      this.subscriptionEndDate = localStorage.getItem('subscriptionEndDate') || '';
      this.academicEmail = localStorage.getItem('academicEmail') || '';
    }
  }
}