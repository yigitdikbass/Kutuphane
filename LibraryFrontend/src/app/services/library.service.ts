import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Book } from '../models/book.model';
import { Student } from '../models/student.model';
import { Loan } from '../models/loan.model';
import { Router } from '@angular/router';
import { isPlatformBrowser } from '@angular/common';
@Injectable({
  providedIn: 'root'
})
export class LibraryService {
  // Visual Studio'da çalışan .NET backend projenin port adresi
  private apiUrl = 'https://localhost:7027/api';

  constructor(
    private http: HttpClient, 
    private router: Router,
    @Inject(PLATFORM_ID) private platformId: Object // 👈 SSR platform kontrolü için eklendi
  ) {
    // 👈 Manuel silinmeyi dinleyen kodun korundu
    if (typeof window !== 'undefined') {
      window.addEventListener('storage', (event) => {
        if (event.key === 'token' && !event.newValue) {
          this.logout();
        }
      });
    }
  }

  private getHeaders() {
    let token = '';
    
    // 👈 Sunucu tarafında patlamaması için güvenli tarayıcı kontrolü eklendi
    if (isPlatformBrowser(this.platformId)) {
      token = localStorage.getItem('token') || '';
    }

    return {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}` // Token'ı burada isteğe ekliyoruz!
      })
    };
  }

  // --- CATEGORY (KATEGORİ) İŞLEMLERİ ---
  // 👈 Kitap ekleme/güncelleme formlarında dropdown için kategorileri getiren metot
  getCategories(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Categories/getallCategories`); 
  }

  // BookService içerisindeki getallBooks metodu:
// library.service.ts içindeki ilgili metot mutlaka şöyle olmalı:
getBooks(pageNumber?: number, pageSize?: number): Observable<any> {
  let params: any = {};
  if (pageNumber && pageSize) {
    params.pageNumber = pageNumber.toString();
    params.pageSize = pageSize.toString();
  }
  
  // 🔥 DİKKAT: Burada '/books/getallBooks' yazdığından emin ol!
  return this.http.get<any>(`${this.apiUrl}/books/getallBooks`, { params });
}

  // Öğrencileri Listeleme (GET)
  getStudents(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/students/getallStudent`);
  }

  // Kitap Ödünç Alma İşlemi (POST)
  borrowBook(loanData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/loans/addLoan`, loanData, this.getHeaders());
  }

  // Kitap Ekleme (FormData için header OLAMAZ)
addBook(bookData: FormData): Observable<any> {
  // Token'ı alıyoruz
  const token = localStorage.getItem('token'); // ya da token'ı tuttuğun yer neredeyse
  
  // Sadece Authorization header'ı ekliyoruz, Content-Type KESİNLİKLE eklemiyoruz!
  const headers = new HttpHeaders({
    'Authorization': `Bearer ${token}`
  });

  return this.http.post<any>(`${this.apiUrl}/books/addBooks`, bookData, { headers });
}
// library.service.ts içine eklenecek metot:

getTop3PopularBooks(): Observable<any> {
  return this.http.get<any>(`${this.apiUrl}/books/top3popular`, this.getHeaders());
}
  updateBook(bookData: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/books/updateBooks`, bookData, this.getHeaders());
  }
  // Kullanıcı Girişi (POST)
  login(credentials: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/auth/login`, credentials);
  }

  // --- LOAN (ÖDÜNÇ) İŞLEMLERİ ---

  addLoan(loanDto: any): Observable<any> {
    // C# tarafındaki [Route("api/[controller]")] ve [HttpPost("addLoan")] ile tam uyumlu URL:
    return this.http.post<any>(`${this.apiUrl}/Loans/addLoan`, loanDto, this.getHeaders());
  }

  // 2. Tüm Ödünçleri Getir ([HttpGet("getallLoans")])
  getLoans(): Observable<any[]> {
    // URL'in sonunun /api/Loans/getalldetailedLoans olduğundan emin ol
    return this.http.get<any[]>('https://localhost:7027/api/Loans/getalldetailedLoans');
  }

  // 3. Detaylı Ödünçleri Getir ([HttpGet("getalldetailedLoans")])
  getDetailedLoans(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/loans/getalldetailedLoans`);
  }

  // 4. Geciken Ödünçleri Getir ([HttpGet("getoverdueLoans")])
  getOverdueLoans(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/loans/getoverdueLoans`);
  }

  // Öğrencinin aktif ödünç aldığı kitapları getirir
  getMyActiveLoans(): Observable<any> {
  // getHeaders() fonksiyonunun içinde Authorization: Bearer <token> olduğundan emin olunmalı
  return this.http.get<any>(`${this.apiUrl}/loans/getmyactiveloans`, this.getHeaders()); 
}

  // 5. Kitap İade Al / Teslim Et ([HttpPost("return/Loan")])
  returnBookLoan(loanId: number): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/loans/return/Loan?loanId=${loanId}`, {}, this.getHeaders());
  }

  // 6. Ödünç Kaydı Sil ([HttpDelete("delete/Loan")])
  deleteLoan(loanId: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/loans/delete/Loan?loanId=${loanId}`, this.getHeaders());
  }

  // Öğrenci Kayıt Ol (Şifre ve DTO ile)
  addStudent(studentData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/students/addStudent`, studentData);
  }

  // 1. Tüm Satın Almaları Listele
  getPurchases(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/purchases/getall`, this.getHeaders());
  }

  // 2. Yeni Satın Alma / Stok Ekle (POST)
  addPurchase(purchaseDto: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/purchases/add`, purchaseDto, this.getHeaders());
  }

  // 1. İstek listesini getir
  getWishlists(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/wishlists`, this.getHeaders());
  }

  // 2. İstek listesine yeni kitap ekle
  addWishlist(wishlistData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/wishlists`, wishlistData, this.getHeaders());
  }

  // 3. İstek listesinden sil
  deleteWishlist(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/wishlists/${id}`, this.getHeaders());
  }

  logout() {
    if (typeof window !== 'undefined' && localStorage) {
      localStorage.removeItem('token');
      localStorage.removeItem('role');
      localStorage.removeItem('userId');
    }
    this.router.navigate(['/login']);
  }
}