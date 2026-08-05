import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { StockSignalRService } from '../../services/stock-signalr.service';
import { AuthService } from '../../services/auth.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'y-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './y-sidebar.html',
})
export class YSidebarComponent implements OnInit, OnDestroy {
  private alertSubscription!: Subscription;

  constructor(
    private stockSignalRService: StockSignalRService,
    private authService: AuthService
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
      return role ? role.trim().toLowerCase() === 'admin' : false;
    }
    return false;
  }

  onLogout(): void {
    // Artık AuthService.logout() kullanıyoruz — token, role ve userId'yi
    // tek yerden temizliyor (öncesinde burada sadece token siliniyordu).
    this.authService.logout();
  }

  ngOnDestroy(): void {
    if (this.alertSubscription) {
      this.alertSubscription.unsubscribe();
    }
  }
}