import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class LoanService {
  private apiUrl = 'https://localhost:7027/api';

  constructor(private http: HttpClient, private authService: AuthService) {}

  addLoan(loanDto: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/Loans/addLoan`, loanDto, this.authService.getHeaders());
  }

  // Not: eski LibraryService'te borrowBook() ve addLoan() birebir aynı
  // endpoint'e (aynı body şekliyle) istek atıyordu — tekrarı kaldırıp
  // borrowBook'u addLoan'a yönlendiriyorum, davranış değişmiyor.
  borrowBook(loanData: any): Observable<any> {
    return this.addLoan(loanData);
  }

  getLoans(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Loans/getalldetailedLoans`);
  }

  getDetailedLoans(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/loans/getalldetailedLoans`);
  }

  getOverdueLoans(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/loans/getoverdueLoans`);
  }

  getMyActiveLoans(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/loans/getmyactiveloans`, this.authService.getHeaders());
  }

  returnBookLoan(loanId: number): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/loans/return/Loan?loanId=${loanId}`, {}, this.authService.getHeaders());
  }

  deleteLoan(loanId: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/loans/delete/Loan?loanId=${loanId}`, this.authService.getHeaders());
  }
}
