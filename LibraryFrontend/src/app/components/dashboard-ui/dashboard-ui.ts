import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { YSidebarComponent } from '../y-sidebar/y-sidebar';
import { FormsModule } from '@angular/forms';
import { ChatService } from '../../services/chat.service';
import { StockSignalRService } from '../../services/stock-signalr.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-dashboard-ui',
  standalone: true,
  imports: [CommonModule, RouterOutlet, YSidebarComponent, FormsModule],
  templateUrl: './dashboard-ui.html'
})
export class DashboardUiComponent implements OnInit, OnDestroy {
  isChatOpen: boolean = false;
  newMessageText: string = '';
  messages: any[] = [
    { senderEmail: 'LibraryBot', messageText: 'Merhaba! Ben kütüphane asistanınızım. Size hangi kitap veya yazar hakkında yardımcı olabilirim?' }
  ];

  stockAlertMessage: string = '';
  private alertSubscription!: Subscription;

  constructor(
    private chatService: ChatService,
    private stockSignalRService: StockSignalRService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.stockSignalRService.startConnection();
    this.alertSubscription = this.stockSignalRService.stockAlert$.subscribe((message: string) => {
      this.stockAlertMessage = message;
      // Servis artık ngZone.run() içinde emit ettiği için normalde gerekmiyor,
      // ama SSR + hydration senaryolarında ekstra güvence olarak bırakıyoruz.
      this.cdr.detectChanges();
    });
  }

  ngOnDestroy(): void {
    if (this.alertSubscription) {
      this.alertSubscription.unsubscribe();
    }
  }

  toggleChat() {
    this.isChatOpen = !this.isChatOpen;
    // KRİTİK: withEventReplay() ile birlikte bazı click event'leri hydration
    // sonrasında Angular'ın normal change detection döngüsünü tetiklemeyebiliyor.
    // Elle detectChanges() çağırarak butonun HER ZAMAN anında açılmasını garantiliyoruz.
    this.cdr.detectChanges();
  }

  sendBotMessage() {
    if (!this.newMessageText.trim()) return;
    const userQuestion = this.newMessageText;
    this.messages.push({ senderEmail: 'user', messageText: userQuestion });
    this.newMessageText = '';
    this.cdr.detectChanges();

    this.chatService.askChatBot(userQuestion).subscribe({
      next: (res) => {
        if (res && res.success) {
          this.messages.push({ senderEmail: 'LibraryBot', messageText: res.reply });
          this.cdr.detectChanges();
        }
      },
      error: () => {
        this.messages.push({ senderEmail: 'LibraryBot', messageText: 'Bağlantı sırasında bir hata oluştu.' });
        this.cdr.detectChanges();
      }
    });
  }
}