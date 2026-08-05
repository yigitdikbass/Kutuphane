import { Injectable, NgZone, PLATFORM_ID, Inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import * as signalR from '@microsoft/signalr';
import { ReplaySubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class StockSignalRService {
  private hubConnection!: signalR.HubConnection;
  // Subject yerine ReplaySubject(1): mesaj, henüz abone olmamış (geç mount olan)
  // component'ler için de kaybolmasın diye son değeri hafızada tutup yeni
  // abonelere anında veriyor.
  private stockAlertSource = new ReplaySubject<string>(1);
  
  public stockAlert$ = this.stockAlertSource.asObservable();

  constructor(
    private ngZone: NgZone,
    @Inject(PLATFORM_ID) private platformId: Object
  ) {
    // Servis ilk yüklendiği anda (uygulama açılır açılmaz) bağlantıyı otomatik başlat
    this.startConnection();
  }

  public startConnection = () => {
    // KRİTİK: Bu servis providedIn:'root' olduğu için Angular SSR her sayfayı
    // Node.js'te render ederken de bu servisin yeni bir örneğini oluşturuyordu,
    // ve constructor her seferinde gerçek bir WebSocket bağlantısı açmaya
    // çalışıyordu — sunucu tarafında hiçbir anlamı olmayan, sürekli açılıp
    // "1006" ile kopan "hayalet" bağlantılar buradan kaynaklanıyordu.
    // isPlatformBrowser kontrolüyle SignalR artık SADECE gerçek tarayıcıda
    // bağlanıyor, Node.js SSR sürecinde hiç denemiyor bile.
    if (!isPlatformBrowser(this.platformId)) {
      return;
    }

    if (this.hubConnection) {
      if (
        this.hubConnection.state === signalR.HubConnectionState.Connected ||
        this.hubConnection.state === signalR.HubConnectionState.Connecting
      ) {
        return;
      }
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:7027/stockHub', {
        transport: signalR.HttpTransportType.WebSockets
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => console.log('SignalR Global Bağlantı Başarılı.'))
      .catch(err => console.log('SignalR Bağlantı Hatası: ', err));

    this.hubConnection.off('ReceiveStockAlert');
    
    this.hubConnection.on('ReceiveStockAlert', (message: string) => {
      // KRİTİK: SignalR'ın WebSocket callback'i, SSR + withEventReplay() ile
      // birlikte bazen Angular'ın zone'unun DIŞINDA çalışıyor — bu durumda
      // stockAlertSource.next() çağrılsa bile hiçbir component ekranını
      // güncellemiyor (change detection tetiklenmiyor). ngZone.run() ile
      // bunu ZORLA Angular'ın zone'una sokuyoruz, zone.js'nin otomatik
      // patch'lemesine güvenmiyoruz.
      this.ngZone.run(() => {
        console.log('Canlı Stok Uyarısı Alındı:', message);
        this.stockAlertSource.next(message);
      });
    });
  }
}