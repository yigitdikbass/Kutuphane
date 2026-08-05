import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { BookService } from '../../services/book.service';
import { CategoryService } from '../../services/category.service';
import { LoanService } from '../../services/loan.service';
import { WishlistService } from '../../services/wishlist.service';
import { Book } from '../../models/book.model';
import { BookListUiComponent } from '../../components/book-list-ui/book-list-ui';
import { YModalComponent } from '../../components/y-modal/y-modal';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-book-list-page',
  standalone: true,
  imports: [CommonModule, FormsModule, BookListUiComponent, YModalComponent],
  templateUrl: './book-list-page.html'
})
export class BookListPageComponent implements OnInit {
  books: Book[] = [];
  allBooks: Book[] = [];
  categories: any[] = [];
  errorMessage: string = '';
  searchTerm: string = '';
  selectedCategory: any = '';

  // 📄 Sayfalama (Pagination) Değişkenleri
  pageNumber: number = 1;
  pageSize: number = 4;
  totalCount: number = 0;

  // Ödünç Alma Modalı İçin Değişkenler
  isModalOpen: boolean = false;
  selectedBookId: number | null = null;
  selectedBook: any = null;
  selectedDueDate: string = '';

  // Güncelleme Modalı İçin Değişkenler
  isUpdateModalOpen: boolean = false;
  selectedBookForUpdate: any = null;
  selectedFileForUpdate: File | null = null;

  constructor(
    private bookService: BookService,
    private categoryService: CategoryService,
    private loanService: LoanService,
    private wishlistService: WishlistService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadBooks();
    this.loadCategories();
  }

  isAdmin(): boolean {
    if (typeof window !== 'undefined' && localStorage) {
      return localStorage.getItem('role') === 'Admin';
    }
    return false;
  }

  loadBooks() {
    if (!this.searchTerm.trim() && !this.selectedCategory) {
      this.bookService.getBooks(this.pageNumber, this.pageSize).subscribe({
        next: (response: any) => {
          const bookList = response.data || response;
          this.books = [...bookList];
          this.totalCount = response.totalCount || bookList.length;
          // KRİTİK: withEventReplay() ile birlikte, özellikle route üzerinden
          // yeniden mount olan component'lerde click sonrası veri güncellense
          // bile ekran otomatik yenilenmiyordu (önceki/sonraki butonları
          // "çalışmıyormuş" gibi görünüyordu). Elle tetikleyip garantiye alıyoruz.
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Kitaplar yüklenirken hata:', err);
          this.cdr.detectChanges();
        }
      });
    }
    else {
      this.bookService.getBooks().subscribe({
        next: (response: any) => {
          const bookList = response.data || response;
          this.allBooks = [...bookList];
          this.filterBooks();
        },
        error: (err) => {
          console.error('Kitaplar yüklenirken hata:', err);
          this.cdr.detectChanges();
        }
      });
    }
  }

  previousPage() {
    if (this.pageNumber > 1) {
      this.pageNumber--;
      this.reloadCurrentView();
    }
  }

  nextPage() {
    if (this.pageNumber * this.pageSize < this.totalCount) {
      this.pageNumber++;
      this.reloadCurrentView();
    }
  }

  // Filtre/arama aktifse elimizdeki allBooks üzerinden sadece tekrar
  // filtreleyip sayfalıyoruz — gereksiz yere backend'e tekrar gitmiyoruz.
  // Filtre yoksa (normal sayfalama modu) backend'den o sayfayı çekiyoruz.
  private reloadCurrentView() {
    if (!this.searchTerm.trim() && !this.selectedCategory) {
      this.loadBooks();
    } else {
      this.filterBooks();
    }
  }

  get totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize) || 1;
  }

  sendWishlistRequest(data: { bookTitle: string, author: string }) {
    const wishlistData = {
      bookTitle: data.bookTitle,
      author: data.author
    };

    this.wishlistService.addWishlist(wishlistData).subscribe({
      next: (response) => {
        alert('Kitap isteğiniz başarıyla admin paneline gönderildi!');
        this.searchTerm = '';
      },
      error: (err) => {
        console.error('İstek gönderilirken hata oluştu:', err);
        alert('İstek gönderilemedi.');
      }
    });
  }

  filterBooks() {
    const query = this.searchTerm.toLowerCase().trim();

    if (query || (this.selectedCategory !== '' && this.selectedCategory !== null && this.selectedCategory !== undefined)) {
      const filtered = this.allBooks.filter(book => {
        const matchesSearch = !query ||
          book.title.toLowerCase().includes(query) ||
          book.author.toLowerCase().includes(query);

        let matchesCategory = true;
        if (this.selectedCategory !== '' && this.selectedCategory !== null && this.selectedCategory !== undefined) {
          matchesCategory = String(book.categoryId) === String(this.selectedCategory);
        }

        return matchesSearch && matchesCategory;
      });

      // KRİTİK: toplam sayı filtrelenmiş TÜM sonuçlara göre hesaplanıyor,
      // ama ekrana sadece o anki sayfaya (pageNumber/pageSize) düşen kısmı
      // gösteriyoruz — önceden "filtered" doğrudan atanıyordu, sayfalama
      // arama/filtre aktifken hiç işlemiyordu.
      this.totalCount = filtered.length;
      const startIndex = (this.pageNumber - 1) * this.pageSize;
      this.books = filtered.slice(startIndex, startIndex + this.pageSize);
      this.cdr.detectChanges();
    }
  }

  onCategoryChange(categoryId: any) {
    this.selectedCategory = categoryId;
    this.pageNumber = 1;
    this.loadBooks();
  }

  onSearch() {
    this.pageNumber = 1;
    this.loadBooks();
  }

  loadCategories() {
    this.categoryService.getCategories().subscribe({
      next: (response: any) => {
        this.categories = response.data || response;
      },
      error: (err) => {
        console.error('Kategoriler yüklenirken hata oluştu:', err);
      }
    });
  }

  handleActionClick(book: any) {
    this.errorMessage = '';
    const availableStock = book.stock !== undefined ? book.stock : (book.currentStock || 0);

    if (availableStock <= 0) {
      this.errorMessage = `"${book.title}" adlı kitabın stoğu tükenmiştir, kiralanamaz!`;
      return;
    }

    this.openBorrowModal(book);
  }

  openBorrowModal(book: any) {
    this.selectedBook = book;
    this.selectedBookId = book.id;
    this.isModalOpen = true;

    const defaultDate = new Date();
    defaultDate.setDate(defaultDate.getDate() + 14);
    this.selectedDueDate = defaultDate.toISOString().split('T')[0];
  }

  closeModal() {
    this.isModalOpen = false;
    this.selectedBookId = null;
    this.selectedBook = null;
  }

  confirmBorrow() {
    if (!this.selectedBookId) return;

    const studentId = (typeof window !== 'undefined' && localStorage.getItem('userId')) ? Number(localStorage.getItem('userId')) : 1;

    const loanData = {
      bookId: this.selectedBookId,
      studentId: studentId,
      dueDate: this.selectedDueDate
    };

    this.loanService.borrowBook(loanData).subscribe({
      next: () => {
        alert('Kitap başarıyla ödünç alındı!');
        this.closeModal();
        this.loadBooks();
      },
      error: (err) => {
        console.error('Ödünç alma hatası:', err);
        alert(err.error?.message || 'Kitap ödünç alınırken bir hata oluştu.');
      }
    });
  }

  openUpdateModal(book: any) {
    this.selectedBookForUpdate = {
      ...book,
      stock: book.stock !== undefined ? book.stock : (book.currentStock || 0)
    };
    this.isUpdateModalOpen = true;
  }

  closeUpdateModal() {
    this.isUpdateModalOpen = false;
    this.selectedBookForUpdate = null;
  }

  onFileSelectedForUpdate(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = () => {
        if (this.selectedBookForUpdate) {
          this.selectedBookForUpdate.imageUrl = reader.result as string;
        }
      };
      reader.readAsDataURL(file);
    }
  }

  confirmUpdate() {
    if (!this.selectedBookForUpdate) return;

    const catId = Number(this.selectedBookForUpdate.categoryId);

    const updateData = {
      id: Number(this.selectedBookForUpdate.id),
      title: String(this.selectedBookForUpdate.title || ''),
      author: String(this.selectedBookForUpdate.author || ''),
      description: String(this.selectedBookForUpdate.description || ''),
      isAvailable: Boolean(this.selectedBookForUpdate.isAvailable),
      stock: Number(this.selectedBookForUpdate.stock || 0),
      imageUrl: this.selectedBookForUpdate.imageUrl || null,
      categoryId: isNaN(catId) || catId <= 0 ? 1 : catId
    };

    this.bookService.updateBook(updateData).subscribe({
      next: () => {
        alert('Kitap başarıyla güncellendi!');
        this.closeUpdateModal();
        this.selectedFileForUpdate = null;
        this.loadBooks();
      },
      error: (err) => {
        console.error('Güncelleme hatası:', err);
        alert(err.error?.message || 'Kitap güncellenirken bir hata oluştu.');
      }
    });
  }

  navigateToAddBook() {
    this.router.navigate(['/dashboard/books/add']);
  }
}