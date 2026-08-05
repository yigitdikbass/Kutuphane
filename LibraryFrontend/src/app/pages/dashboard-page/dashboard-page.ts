import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardUiComponent } from '../../components/dashboard-ui/dashboard-ui';
import { LibraryService } from '../../services/library.service'; // 🔑 Servis yolu projenize göre değişebilir

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard-page.html',
  styleUrls: ['./dashboard-page.css']
})
export class DashboardPageComponent implements OnInit {

  popularBooks: any[] = [];

  constructor(private libraryService: LibraryService) {}

  ngOnInit(): void {
    this.loadPopularBooks();
  }

  loadPopularBooks() {
    this.libraryService.getTop3PopularBooks().subscribe({
      next: (response: any) => {
        this.popularBooks = response.data || response;
      },
      error: (err: any) => {
        console.error('Popüler kitaplar yüklenemedi:', err);
      }
    });
  }
}