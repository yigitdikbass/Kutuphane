import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LibraryService } from '../../services/library.service';
import { LoanListUiComponent } from '../../components/loan-list-ui/loan-list-ui';

@Component({
  selector: 'app-loan-list-page',
  standalone: true,
  imports: [CommonModule, LoanListUiComponent],
  templateUrl: './loan-list-page.html'
})
export class LoanListPageComponent implements OnInit {
  loans: any[] = [];
  errorMessage: string = '';

  // 👈 Tablo sütunları artık tam istenildiği gibi Page katmanında
  tableColumns = [
    
    { header: 'Kitap', field: 'bookTitle' },
    { header: 'Öğrenci', field: 'studentFullName' },
    { header: 'Ödünç Veriliş Tarihi', field: 'loanDate' },
    { header: 'Son Teslim Tarihi', field: 'dueDate' }
  ];

  constructor(private libraryService: LibraryService) {}

  ngOnInit(): void {
    this.loadLoans();
  }

  loadLoans() {
    this.libraryService.getLoans().subscribe({
      next: (response: any) => {
        this.loans = response.data || response;
      },
      error: (err) => {
        console.error('Ödünç kayıtları yüklenirken hata oluştu:', err);
        this.errorMessage = 'Ödünç listesi alınamadı.';
      }
    });
  }

  handleReturnBook(loanId: number) {
    this.libraryService.returnBookLoan(loanId).subscribe({
      next: () => {
        alert('Kitap başarıyla iade alındı!');
        this.loadLoans();
      },
      error: (err) => {
        console.error('İade işlemi başarısız:', err);
        alert(err.error?.message || 'İade işlemi sırasında bir hata oluştu.');
      }
    });
  }
}