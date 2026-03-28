import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DepartmentService {
  private apiUrl = 'https://localhost:7082/api/Department';

  constructor(private http: HttpClient) {}

  getTeachers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/teachers`);
  }

  grantAddStudentPermission(teacherId: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/grant-add-student/${teacherId}`, {});
  }

  removeAddStudentPermission(teacherId: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/remove-add-student/${teacherId}`, {});
  }

  grantCreateClassPermission(teacherId: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/grant-create-class/${teacherId}`, {});
  }

  removeCreateClassPermission(teacherId: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/remove-create-class/${teacherId}`, {});
  }

  assignTeacherToClass(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/assign-teacher-to-class`, data);
  }

  removeTeacherFromClass(classRoomId: number, teacherId: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/remove-teacher-from-class/${classRoomId}/${teacherId}`);
  }
}