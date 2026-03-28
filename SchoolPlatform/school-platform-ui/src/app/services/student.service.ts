import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  private apiUrl = 'https://localhost:7082/api/Students';

  constructor(private http: HttpClient) {}

  createStudent(data: any): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }

  getMyStudents(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/my-students`);
  }

  getStudentsByClass(classId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/class/${classId}`);
  }
}