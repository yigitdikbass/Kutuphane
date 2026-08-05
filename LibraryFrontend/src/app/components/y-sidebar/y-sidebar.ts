import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common'; // <-- 1. CommonModule eklendi (*ngIf için)
import { RouterModule, Router } from '@angular/router'; // routerLink için
import { StockSignalRService } from '../../services/stock-signalr.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'y-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule], // <-- 2. imports dizisine CommonModule dahil edildi
  templateUrl: './y-sidebar.html',
})
export class YSidebarComponent implements OnInit, OnDestroy {
  private alertSubscription!: Subscription;

  constructor(
    private stockSignalRService: StockSignalRService,
    private router: Router // Çıkış yapınca yönlendirme yapmak için
  ) {}

  ngOnInit(): void {
    console.log("Sidebar yüklendi, SignalR başlatılıyor...");
    this.stockSignalRService.startConnection();

    this.alertSubscription = this.stockSignalRService.stockAlert$.subscribe((message: string) => {
      console.log('Sidebar Stok Uyarısı Alındı:', message);
    });
  }

  isAdmin(): boolean {
  if (typeof window !== 'undefined' && localStorage) {
    const role = localStorage.getItem('role');
    // Boşlukları temizleyip büyük/küçük harf duyarlılığı olmadan 'admin' olup olmadığını kontrol ediyoruz
    return role ? role.trim().toLowerCase() === 'admin' : false;
  }
  return false;
}

  // 3. HTML'de aranan fakat eksik olan onLogout fonksiyonu eklendi
  onLogout(): void {
    localStorage.removeItem('token'); // Veya giriş token'ını temizleme işlemi
    this.router.navigate(['/login']); // Login sayfasına yönlendirme
  }

  ngOnDestroy(): void {
    if (this.alertSubscription) {
      this.alertSubscription.unsubscribe();
    }
  }
}