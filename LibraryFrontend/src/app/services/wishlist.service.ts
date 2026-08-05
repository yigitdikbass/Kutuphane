import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class WishlistService {
  private apiUrl = 'https://localhost:7027/api';

  constructor(private http: HttpClient, private authService: AuthService) {}

  getWishlists(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/wishlists`, this.authService.getHeaders());
  }

  addWishlist(wishlistData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/wishlists`, wishlistData, this.authService.getHeaders());
  }

  deleteWishlist(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/wishlists/${id}`, this.authService.getHeaders());
  }
}
