import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-teacher-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './teacher-dashboard.component.html'
})
export class TeacherDashboardComponent {
  fullName = localStorage.getItem('fullName');
  role = localStorage.getItem('role');
  schoolId = localStorage.getItem('schoolId');
  canAddStudent = localStorage.getItem('canAddStudent') === 'true';
  canCreateClass = localStorage.getItem('canCreateClass') === 'true';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}