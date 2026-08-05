import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardUiComponent } from '../../components/dashboard-ui/dashboard-ui';
import { BookService } from '../../services/book.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard-page.html',
  styleUrls: ['./dashboard-page.css']
})
export class DashboardPageComponent implements OnInit {

  popularBooks: any[] = [];

  constructor(private bookService: BookService) {}

  ngOnInit(): void {
    this.loadPopularBooks();
  }

  loadPopularBooks() {
    this.bookService.getTop3PopularBooks().subscribe({
      next: (response: any) => {
        this.popularBooks = response.data || response;
      },
      error: (err: any) => {
        console.error('Popüler kitaplar yüklenemedi:', err);
      }
    });
  }
}