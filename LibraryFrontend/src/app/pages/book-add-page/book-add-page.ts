import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { LibraryService } from '../../services/library.service';
import { BookAddUiComponent } from '../../components/book-add-ui/book-add-ui';

@Component({
  selector: 'app-book-add-page',
  standalone: true,
  imports: [CommonModule, BookAddUiComponent],
  templateUrl: './book-add-page.html'
})
export class BookAddPageComponent implements OnInit {
  book = {
    title: '',
    author: '',
    description: '',
    stock: 0,
    imageUrl: '', 
    isAvailable: true,
    categoryId: null,
    contentFile: null as File | null // 👈 TXT dosyasını tutacak değişken
  };

  categories: any[] = [];

  constructor(private libraryService: LibraryService, private router: Router) {}

  ngOnInit(): void {
    this.getCategories();
  }

  getCategories() {
    this.libraryService.getCategories().subscribe({
      next: (response: any) => {
        this.categories = response.data || response;
      },
      error: (err) => {
        console.error('Kategoriler yüklenirken hata oluştu:', err);
      }
    });
  }

  // Kapak Resmi Seçildiğinde
  onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = () => {
        this.book.imageUrl = reader.result as string;
      };
      reader.readAsDataURL(file);
    }
  }

  // 👈 Kitap İçeriği (.txt) Seçildiğinde
  onContentFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      this.book.contentFile = file;
    }
  }

 saveBook() {
    const catId = Number(this.book.categoryId);

    const formData = new FormData();
    formData.append('title', String(this.book.title || ''));
    formData.append('author', String(this.book.author || ''));
    formData.append('description', String(this.book.description || ''));
    formData.append('stock', String(this.book.stock || 0));
    formData.append('isAvailable', String(this.book.isAvailable));
    formData.append('categoryId', String(isNaN(catId) || catId <= 0 ? 1 : catId));
    
    if (this.book.imageUrl) {
      formData.append('imageUrl', this.book.imageUrl);
    }
    
    // TXT dosyası eklenmişse FormData'ya ekle
    if (this.book.contentFile) {
      formData.append('contentFile', this.book.contentFile);
    }

    this.libraryService.addBook(formData).subscribe({
      next: () => {
        alert('Kitap başarıyla ve içeriğiyle birlikte eklendi!');
        this.router.navigate(['/dashboard/books']);
      },
      error: (err) => {
        console.error('Kitap eklenirken detaylı hata:', err);
        // Backend'den gelen detaylı hata mesajını görmek için:
        const errorMsg = err.error?.message || err.message || 'Kitap eklenemedi.';
        alert(errorMsg);
      }
    });
  }
}