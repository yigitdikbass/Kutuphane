import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-book-list-ui',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './book-list-ui.html'
})
export class BookListUiComponent {
  @Input() books: any[] = [];
  @Input() allBooks: any[] = []; // 👈 Tüm kitapları dışarıdan almak için input ekledik
  @Input() errorMessage: string = '';
  @Input() isAdmin: boolean = false;
  
  @Input() searchTerm: string = ''; 
  @Output() searchTermChange = new EventEmitter<string>();

  @Output() navigateToAddBook = new EventEmitter<void>();
  @Output() actionClick = new EventEmitter<any>();
  @Output() updateClick = new EventEmitter<any>();
  @Output() search = new EventEmitter<void>(); 

  @Input() categories: any[] = []; 
  @Input() selectedCategory: any = '';
  @Output() categoryChange = new EventEmitter<any>();

  @Output() sendWishlist = new EventEmitter<{ bookTitle: string, author: string }>();

  isWishlistModalOpen: boolean = false;
  modalBookTitle: string = '';
  modalAuthor: string = '';

  

  openWishlistModal() {
    if (!this.searchTerm || this.searchTerm.trim() === '') {
      alert('Lütfen önce arama çubuğuna aradığınız kitabın adını yazın.');
      return;
    }
    this.modalBookTitle = this.searchTerm;
    this.modalAuthor = '';
    this.isWishlistModalOpen = true;
  }

  closeWishlistModal() {
    this.isWishlistModalOpen = false;
  }

  submitWishlist() {
    if (!this.modalBookTitle || this.modalBookTitle.trim() === '') {
      alert('Lütfen kitap adını boş bırakmayın.');
      return;
    }

    const authorToSend = this.modalAuthor && this.modalAuthor.trim() !== '' ? this.modalAuthor.trim() : 'Belirtilmemiş';

    this.sendWishlist.emit({
      bookTitle: this.modalBookTitle.trim(),
      author: authorToSend
    });

    this.isWishlistModalOpen = false;
  }

  onCategoryChange(categoryId: any) {
    this.categoryChange.emit(categoryId);
  }
}