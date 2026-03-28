import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7082/api/Auth';
  private superAdminUrl = 'https://localhost:7082/api/SuperAdmin';

  constructor(private http: HttpClient) {}

  login(data: { email: string; password: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, data);
  }

  registerDirector(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register-director`, data);
  }

  registerTeacher(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register-teacher`, data);
  }

  registerDirectorBySuperAdmin(data: any): Observable<any> {
    return this.http.post(`${this.superAdminUrl}/register-director-school`, data);
  }

  getAllSchools(): Observable<any[]> {
    return this.http.get<any[]>(`${this.superAdminUrl}/schools`);
  }

  blockSchool(schoolId: number): Observable<any> {
    return this.http.put(`${this.superAdminUrl}/block-school/${schoolId}`, {});
  }

  unblockSchool(schoolId: number): Observable<any> {
    return this.http.put(`${this.superAdminUrl}/unblock-school/${schoolId}`, {});
  }

  acceptSchool(schoolId: number): Observable<any> {
    return this.http.put(`${this.superAdminUrl}/accept-school/${schoolId}`, {});
  }

  rejectSchool(schoolId: number): Observable<any> {
    return this.http.put(`${this.superAdminUrl}/reject-school/${schoolId}`, {});
  }

  changePassword(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/change-password`, data);
  }

  updateProfile(data: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/update-profile`, data);
  }

  saveSession(response: any): void {
    localStorage.setItem('token', response.token);
    localStorage.setItem('fullName', response.fullName);
    localStorage.setItem('role', response.role);
    localStorage.setItem('schoolId', response.schoolId);
    localStorage.setItem('canAddStudent', String(response.canAddStudent));
    localStorage.setItem('canCreateClass', String(response.canCreateClass));
    localStorage.setItem('mustChangePassword', String(response.mustChangePassword));
    localStorage.setItem('isFirstLogin', String(response.isFirstLogin));
    localStorage.setItem('schoolAccepted', String(response.schoolAccepted));
    localStorage.setItem('subscriptionEndDate', response.subscriptionEndDate ?? '');
    localStorage.setItem('academicEmail', response.academicEmail ?? '');
  }

  logout(): void {
    localStorage.clear();
  }
}