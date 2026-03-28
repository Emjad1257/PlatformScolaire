import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ClassRoomService {
  private apiUrl = 'https://localhost:7082/api/ClassRooms';

  constructor(private http: HttpClient) {}

  createClass(data: any): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }

  getMyClasses(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/my-classes`);
  }

  getAllBySchool(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/school-classes`);
  }
}