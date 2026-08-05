import { Injectable } from '@angular/core';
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

  constructor() {
    // Servis ilk yüklendiği anda (uygulama açılır açılmaz) bağlantıyı otomatik başlat
    this.startConnection();
  }

  public startConnection = () => {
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
      console.log('Canlı Stok Uyarısı Alındı:', message);
      this.stockAlertSource.next(message);
    });
  }
}