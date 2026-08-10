import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { BookService } from '../../services/book.service';
import { CategoryService } from '../../services/category.service';
import { AlertService } from '../../services/alert.service';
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
    contentFile: null as File | null
  };

  categories: any[] = [];

  constructor(
    private bookService: BookService,
    private categoryService: CategoryService,
    private alertService: AlertService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.getCategories();
  }

  getCategories() {
    this.categoryService.getCategories().subscribe({
      next: (response: any) => {
        this.categories = response.data || response;
      },
      error: (err) => {
        console.error('Kategoriler yüklenirken hata oluştu:', err);
      }
    });
  }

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

    if (this.book.contentFile) {
      formData.append('contentFile', this.book.contentFile);
    }

    this.bookService.addBook(formData).subscribe({
      next: async () => {
        await this.alertService.success('Kitap başarıyla ve içeriğiyle birlikte eklendi!');
        this.router.navigate(['/dashboard/books']);
      },
      error: (err) => {
        console.error('Kitap eklenirken detaylı hata:', err);
        const errorMsg = err.error?.message || err.message || 'Kitap eklenemedi.';
        this.alertService.error(errorMsg);
      }
    });
  }
}