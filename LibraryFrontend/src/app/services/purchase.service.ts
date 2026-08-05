import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class PurchaseService {
  private apiUrl = 'https://localhost:7027/api';

  constructor(private http: HttpClient, private authService: AuthService) {}

  getPurchases(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/purchases/getall`, this.authService.getHeaders());
  }

  addPurchase(purchaseDto: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/purchases/add`, purchaseDto, this.authService.getHeaders());
  }
}
