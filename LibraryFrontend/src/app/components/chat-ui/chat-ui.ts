import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChatService, MessageDto } from '../../services/chat.service';
import { LibraryService } from '../../services/library.service'; // <-- Kendi merkezi servisinin yolu
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-chat-ui',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat-ui.html',

})
export class ChatUiComponent implements OnInit, OnDestroy {
  currentUserEmail: string = ''; 
  users: any[] = []; // Veritabanından gelen öğrenciler
  selectedUserEmail: string | null = null;
  
  messages: MessageDto[] = [];
  newMessageText: string = '';
  
  private messageSub!: Subscription;

  constructor(
    private chatService: ChatService,
    private libraryService: LibraryService, // <-- Merkezi servisi içeri alıyoruz
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    // 1. Giriş yapan kullanıcının e-postasını localStorage'dan alalım
    if (typeof window !== 'undefined' && localStorage) {
      this.currentUserEmail = localStorage.getItem('userEmail') || 'ogrenci@library.com';
    }

    // 2. SignalR bağlantısını başlat ve e-postayı kaydet
    this.chatService.startConnection(this.currentUserEmail);

    // 3. Mevcut LibraryService üzerinden öğrencileri çek
    this.loadStudents();

    // 4. Anlık gelen mesajları dinle
    // 4. Anlık gelen mesajları dinle
this.messageSub = this.chatService.currentMessage$.subscribe(message => {
  if (message) {
    if (
      (message.senderEmail === this.selectedUserEmail && message.receiverEmail === this.currentUserEmail) ||
      (message.senderEmail === this.currentUserEmail && message.receiverEmail === this.selectedUserEmail)
    ) {
      this.messages.push(message);
      
      // ANINDA EKRANA YANSıtması için Angular'a haber veriyoruz:
      this.cdr.detectChanges(); 
    }
  }
});

  }

  // LibraryService içindeki getStudents metodunu kullanıyoruz
  loadStudents() {
  this.libraryService.getStudents().subscribe({
    next: (response: any) => {
      console.log('Backendden gelen ham öğrenci verisi:', response);

      // Backend'den { data: [...], success: true, message: '...' } şeklinde geldiği için response.data kullanıyoruz
      const studentList = response && response.data ? response.data : [];

      // Kendimizi listeden çıkarıp listeye atıyoruz
      this.users = Array.isArray(studentList) ? studentList.filter((s: any) => s.email !== this.currentUserEmail) : [];
    },
    error: (err) => console.error('Öğrenciler yüklenirken hata oluştu:', err)
  });
}

  selectUser(userEmail: string) {
    this.selectedUserEmail = userEmail;
    this.loadChatHistory();
  }

  loadChatHistory() {
    if (!this.selectedUserEmail) return;

    this.chatService.getMessageHistory(this.currentUserEmail, this.selectedUserEmail).subscribe({
      next: (data) => {
        this.messages = data;
      },
      error: (err) => console.error('Geçmiş yüklenirken hata:', err)
    });
  }

  sendMessage() {
  if (!this.newMessageText.trim() || !this.selectedUserEmail) return;

  // Eskiden 3 parametre yolluyorduk, artık 2 parametre yolluyoruz:
  this.chatService.sendPrivateMessage(this.selectedUserEmail, this.newMessageText)
    .then(() => {
      this.newMessageText = '';
    })
    .catch(err => console.error('Gönderme hatası:', err));
}

  ngOnDestroy(): void {
    if (this.messageSub) {
      this.messageSub.unsubscribe();
    }
  }
}