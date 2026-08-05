import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class BookService {
  private apiUrl = 'https://localhost:7027/api';

  constructor(private http: HttpClient, private authService: AuthService) {}

  getBooks(pageNumber?: number, pageSize?: number): Observable<any> {
    let params: any = {};
    if (pageNumber && pageSize) {
      params.pageNumber = pageNumber.toString();
      params.pageSize = pageSize.toString();
    }
    return this.http.get<any>(`${this.apiUrl}/books/getallBooks`, { params });
  }

  addBook(bookData: FormData): Observable<any> {
    // FormData için Content-Type header'ı KESİNLİKLE eklenmemeli, tarayıcı kendi ayarlar.
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${this.authService.getToken()}`
    });
    return this.http.post<any>(`${this.apiUrl}/books/addBooks`, bookData, { headers });
  }

  updateBook(bookData: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/books/updateBooks`, bookData, this.authService.getHeaders());
  }

  getTop3PopularBooks(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/books/top3popular`, this.authService.getHeaders());
  }
}
