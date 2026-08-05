import { HttpInterceptorFn, HttpErrorResponse, HttpResponse } from '@angular/common/http';
import { catchError, tap, throwError } from 'rxjs';

// URL'leri ve metotları insanların okuyabileceği hikayelere çeviren yardımcı fonksiyon
function getFriendlyDescription(method: string, url: string): string {
  if (url.includes('auth/login')) return 'Kullanıcı sisteme giriş yapmaya çalıştı';
  if (url.includes('books/getallBooks')) return 'Tüm kitaplar listelendi';
  if (url.includes('Categories/getallCategories')) return 'Kategori listesi getirildi';
  if (url.includes('students/getallStudent')) return 'Öğrenci listesi görüntülendi';
  if (url.includes('messages/history')) return 'Mesaj geçmişi yüklendi';
  if (url.includes('stockHub')) return 'Canlı stok bağlantısı (SignalR)';
  if (url.includes('chathub')) return 'Canlı sohbet bağlantısı (SignalR)';
  
  return `${method} isteği yapıldı: ${url}`;
}

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const startTime = performance.now();
  const actionDescription = getFriendlyDescription(req.method, req.url);

  console.log(`%c[ÖZET] 🚀 ${actionDescription} (Başladı)`, 'color: #007acc; font-weight: bold;');

  return next(req).pipe(
    tap(event => {
      if (event instanceof HttpResponse) {
        const duration = (performance.now() - startTime).toFixed(0);
        console.log(`%c[ÖZET] ✅ ${actionDescription} - Başarıyla Tamamlandı (${duration}ms)`, 'color: #28a745; font-weight: bold;');
      }
    }),
    catchError((error: HttpErrorResponse) => {
      const duration = (performance.now() - startTime).toFixed(0);
      let errorMessage = 'Beklenmeyen bir hata oluştu.';

      if (error.error && error.error.message) {
        errorMessage = error.error.message;
      } else {
        switch (error.status) {
          case 400: errorMessage = 'Geçersiz istek yapıldı.'; break;
          case 401: errorMessage = 'Bu işlem için yetkiniz yok, lütfen giriş yapın.'; break;
          case 404: errorMessage = 'Aranan kaynak bulunamadı.'; break;
          case 500: errorMessage = 'Sunucu tarafında bir hata oluştu.'; break;
          default: errorMessage = `Sunucuya ulaşılamadı (Kod: ${error.status}).`; break;
        }
      }

      console.error(`%c[ÖZET] ❌ ${actionDescription} - Başarısız Oldu (${duration}ms): ${errorMessage}`, 'color: #dc3545; font-weight: bold;');

      return throwError(() => new Error(errorMessage));
    })
  );
};