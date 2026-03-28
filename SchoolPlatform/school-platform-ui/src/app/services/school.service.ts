import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SchoolService {

  private apiUrl = 'https://localhost:7082/api/Schools';

  constructor(private http: HttpClient) {}

  // GET all schools
  getSchools(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  // POST create school ✅ (manquait chez toi)
  createSchool(data: any): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }
}