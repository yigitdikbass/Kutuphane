import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { WishlistService } from '../../services/wishlist.service';
import { BookService } from '../../services/book.service';

@Component({
  selector: 'app-wishlist',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './wishlist.html',
  styleUrls: ['./wishlist.scss']
})
export class WishlistComponent implements OnInit {
  wishlists: any[] = [];
  allBooks: any[] = [];
  isLoading: boolean = false;

  constructor(
    private wishlistService: WishlistService,
    private bookService: BookService
  ) {}

  ngOnInit(): void {
    this.loadWishlists();
    this.loadAllBooks();
  }

  loadWishlists() {
    this.isLoading = true;
    this.wishlistService.getWishlists().subscribe({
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

  loadAllBooks() {
    this.bookService.getBooks().subscribe({
      next: (response) => {
        this.allBooks = response.data || response;
      },
      error: (err) => {
        console.error('Kitaplar yüklenirken hata:', err);
      }
    });
  }

  isBookAlreadyAdded(bookTitle: string): boolean {
    if (!bookTitle || !this.allBooks) return false;
    return this.allBooks.some(b => b.title.toLowerCase().trim() === bookTitle.toLowerCase().trim());
  }

  deleteWishlist(id: number) {
    if (confirm('Bu isteği silmek/reddetmek istediğinize emin misiniz?')) {
      this.wishlistService.deleteWishlist(id).subscribe({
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