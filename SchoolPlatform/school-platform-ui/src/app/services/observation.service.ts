import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ObservationService {
  private apiUrl = 'https://localhost:7082/api/StudentObservations';

  constructor(private http: HttpClient) {}

  createObservation(data: any): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }

  getStudentObservations(studentId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/student/${studentId}`);
  }
}