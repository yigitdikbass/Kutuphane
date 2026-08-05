import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  private apiUrl = 'https://localhost:7027/api';

  constructor(private http: HttpClient) {}

  getStudents(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/students/getallStudent`);
  }

  addStudent(studentData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/students/addStudent`, studentData);
  }
}
