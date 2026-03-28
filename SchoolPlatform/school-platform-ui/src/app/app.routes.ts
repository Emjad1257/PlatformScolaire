import { Routes } from '@angular/router';

import { LoginComponent } from './pages/login/login.component';
import { DirectorRegisterComponent } from './pages/director-register/director-register.component';
import { TeacherRegisterComponent } from './pages/teacher-register/teacher-register.component';

import { DirectorDashboardComponent } from './pages/director-dashboard/director-dashboard.component';
import { TeacherDashboardComponent } from './pages/teacher-dashboard/teacher-dashboard.component';
import { HeadDepartmentDashboardComponent } from './pages/head-department-dashboard/head-department-dashboard.component';
import { SuperAdminDashboardComponent } from './pages/super-admin-dashboard/super-admin-dashboard.component';

import { ChangePasswordComponent } from './pages/change-password/change-password.component';
import { ProfileComponent } from './pages/profile/profile.component';

import { CreateClassComponent } from './pages/create-class/create-class.component';
import { MyClassesComponent } from './pages/my-classes/my-classes.component';

import { CreateStudentComponent } from './pages/create-student/create-student.component';
import { MyStudentsComponent } from './pages/my-students/my-students.component';
import { ClassStudentsComponent } from './pages/class-students/class-students.component';
import { StudentObservationComponent } from './pages/student-observation/student-observation.component';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: LoginComponent },

  { path: 'super-admin-dashboard', component: SuperAdminDashboardComponent },

  { path: 'director-register', component: DirectorRegisterComponent },
  { path: 'teacher-register', component: TeacherRegisterComponent },

  { path: 'director-dashboard', component: DirectorDashboardComponent },
  { path: 'teacher-dashboard', component: TeacherDashboardComponent },
  { path: 'head-department-dashboard', component: HeadDepartmentDashboardComponent },

  { path: 'change-password', component: ChangePasswordComponent },
  { path: 'profile', component: ProfileComponent },

  { path: 'create-class', component: CreateClassComponent },
  { path: 'my-classes', component: MyClassesComponent },

  { path: 'class-students/:id', component: ClassStudentsComponent },
  { path: 'create-student', component: CreateStudentComponent },
  { path: 'my-students', component: MyStudentsComponent },

  { path: 'student-observation/:studentId', component: StudentObservationComponent },

  { path: '**', redirectTo: 'login' }
];