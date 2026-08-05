import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LoanService } from '../../services/loan.service';

@Component({
  selector: 'app-my-loans-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-loans-page.html'
})
export class MyLoansPageComponent implements OnInit {
  activeLoans: any[] = [];
  errorMessage: string = '';
  isReaderOpen: boolean = false;
  readingBookContent: string = '';
  readingBookTitle: string = '';

  constructor(private loanService: LoanService) {}

  ngOnInit(): void {
    this.loadMyActiveLoans();
  }

  openReader(content: string, title: string) {
    this.readingBookContent = content;
    this.readingBookTitle = title;
    this.isReaderOpen = true;
  }

  returnBook(loanId: number) {
    if (confirm('Bu kitabı erken iade etmek istediğinize emin misiniz?')) {
      this.loanService.returnBookLoan(loanId).subscribe({
        next: (res) => {
          this.loadMyActiveLoans();
        },
        error: (err) => {
          this.errorMessage = err.error?.message || 'İade işlemi başarısız oldu.';
        }
      });
    }
  }

  loadMyActiveLoans() {
    this.loanService.getMyActiveLoans().subscribe({
      next: (response: any) => {
        this.activeLoans = response.data || response;
      },
      error: (err) => {
        console.error('Aktif ödünçler yüklenirken hata:', err);
        this.errorMessage = 'Aktif ödünçleriniz getirilemedi.';
      }
    });
  }
}