import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Student } from '../models/student';

@Injectable({
  providedIn: 'root'
})
export class StudentService {

  private apiUrl = 'https://localhost:7263/api/StudentAPI';

  constructor(private http: HttpClient) {}


  // =========================
  // GET
  // =========================

  getStudents(): Observable<Student[]> {

    return this.http.get<Student[]>(this.apiUrl);

  }


  // =========================
  // POST
  // =========================

  addStudent(student: Student): Observable<any> {

    return this.http.post(
      this.apiUrl,
      student,
      {
        responseType: 'text'
      }
    );

  }


  // =========================
  // PUT
  // =========================

  updateStudent(
    id: number,
    student: Student
  ): Observable<any> {

    return this.http.put(
      `${this.apiUrl}/${id}`,
      student,
      {
        responseType: 'text'
      }
    );

  }


  // =========================
  // DELETE
  // =========================

  deleteStudent(id: number): Observable<any> {

    return this.http.delete(
      `${this.apiUrl}/${id}`,
      {
        responseType: 'text'
      }
    );

  }

}