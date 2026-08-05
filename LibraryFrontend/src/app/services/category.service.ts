import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  private apiUrl = 'https://localhost:7027/api';

  // Frontend cache: kategoriler neredeyse hiç değişmiyor, o yüzden TTL
  // süresince (5 dk) backend'e (ve dolayısıyla Redis'e) hiç istek atmıyoruz.
  // Backend'deki Redis cache'in üstüne, tarayıcı tarafında ek bir katman.
  private cachedCategories: any[] | null = null;
  private cacheTimestamp = 0;
  private readonly CACHE_TTL_MS = 5 * 60 * 1000; // 5 dakika

  constructor(private http: HttpClient) {}

  getCategories(): Observable<any[]> {
    const cacheIsValid =
      this.cachedCategories !== null &&
      (Date.now() - this.cacheTimestamp) < this.CACHE_TTL_MS;

    if (cacheIsValid) {
      return of(this.cachedCategories as any[]);
    }

    return this.http.get<any[]>(`${this.apiUrl}/Categories/getallCategories`).pipe(
      tap(categories => {
        this.cachedCategories = categories;
        this.cacheTimestamp = Date.now();
      })
    );
  }

  // Sistemde şu an kategori ekleme/silme akışı yok. İleride eklenirse,
  // o metotların başarılı dönüşünde bu fonksiyon çağrılıp cache temizlenmeli.
  invalidateCache(): void {
    this.cachedCategories = null;
  }
}
