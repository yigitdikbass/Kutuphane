import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { LibraryService } from '../../services/library.service';

@Component({
  selector: 'app-wishlist',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './wishlist.html',
  styleUrls: ['./wishlist.scss']
})
export class WishlistComponent implements OnInit {
  wishlists: any[] = [];
  allBooks: any[] = []; // 👈 Kütüphanedeki tüm kitapları tutacağımız liste
  isLoading: boolean = false;

  constructor(private libraryService: LibraryService) {}

  ngOnInit(): void {
    this.loadWishlists();
    this.loadAllBooks(); // 👈 Sayfa açıldığında kütüphanedeki kitapları da çekiyoruz
  }

  loadWishlists() {
    this.isLoading = true;
    this.libraryService.getWishlists().subscribe({
      next: (response) => {
        this.wishlists = response.data || response;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('İstek listesi yüklenirken hata oluştu:', err);
        this.isLoading = false;
      }
    });
  }

  // 👈 Kütüphanedeki mevcut kitapları çeken fonksiyon
  loadAllBooks() {
    this.libraryService.getBooks().subscribe({
      next: (response) => {
        this.allBooks = response.data || response;
      },
      error: (err) => {
        console.error('Kitaplar yüklenirken hata:', err);
      }
    });
  }

  // 👈 İstek listesindeki kitabın kütüphanede olup olmadığını kontrol eden fonksiyon
  isBookAlreadyAdded(bookTitle: string): boolean {
    if (!bookTitle || !this.allBooks) return false;
    return this.allBooks.some(b => b.title.toLowerCase().trim() === bookTitle.toLowerCase().trim());
  }

  deleteWishlist(id: number) {
    if (confirm('Bu isteği silmek/reddetmek istediğinize emin misiniz?')) {
      this.libraryService.deleteWishlist(id).subscribe({
        next: () => {
          this.wishlists = this.wishlists.filter(w => w.id !== id);
        },
        error: (err) => {
          console.error('Silme işleminde hata:', err);
        }
      });
    }
  }
}