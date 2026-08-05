import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';

export interface MessageDto {
  id: number;
  senderEmail: string;
  receiverEmail: string;
  messageText: string;
  sendDate: Date;
}

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private hubConnection!: signalR.HubConnection;
  private messageSource = new BehaviorSubject<MessageDto | null>(null);
  public currentMessage$ = this.messageSource.asObservable();

  private apiUrl = 'https://localhost:7027/api/messages';

  constructor(private http: HttpClient) {}

  // 1. SignalR Bağlantısını Başlatma ve E-posta Kaydı
  public startConnection(email: string) {
    this.hubConnection = new signalR.HubConnectionBuilder()
  .withUrl('https://localhost:7027/chathub', {
    accessTokenFactory: () => {
      // LocalStorage'dan veya state'den JWT token'ı alıp dönüyoruz
      return localStorage.getItem('token') || '';
    }
  })
  .withAutomaticReconnect()
  .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('SignalR bağlantısı başarılı.');
        // Bağlantı kurulur kurulmaz e-postamızı sunucuya bildiriyoruz
        this.registerUser(email);
      })
      .catch(err => console.log('Bağlantı hatası: ', err));

    // Sunucudan mesaj geldiğinde tetiklenecek dinleyici
    this.hubConnection.on('ReceiveMessage', (message: MessageDto) => {
      this.messageSource.next(message);
    });
  }

  private registerUser(email: string) {
    this.hubConnection.invoke('RegisterUser', email)
      .catch(err => console.error('Kayıt hatası: ', err));
  }

  // 2. Özel Mesaj Gönderme
  public sendPrivateMessage(receiverEmail: string, messageText: string) {
  // Backend artık senderEmail'i token'dan aldığı için buraya sadece alıcı ve mesaj metnini yolluyoruz
  return this.hubConnection.invoke('SendPrivateMessage', receiverEmail, messageText)
    .catch(err => console.error('Mesaj gönderme hatası: ', err));
}

  // 3. Geçmiş Mesajları Çekme (HTTP GET)
  public getMessageHistory(user1: string, user2: string): Observable<MessageDto[]> {
    return this.http.get<MessageDto[]>(`${this.apiUrl}/history?user1=${user1}&user2=${user2}`);
  }

  public askChatBot(message: string): Observable<any> {
  // Artık düz string yerine nesne (object) gönderiyoruz, bu hiçbir zaman model binding hatası vermez!
  return this.http.post<any>(`${this.apiUrl.replace('/messages', '')}/chatbot/ask`, { message: message });
}
}