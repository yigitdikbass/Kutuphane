import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { YTableComponent } from '../y-table/y-table';

@Component({
  selector: 'app-loan-list-ui',
  standalone: true,
  imports: [CommonModule, YTableComponent],
  templateUrl: './loan-list-ui.html'
})
export class LoanListUiComponent {
  @Input() loans: any[] = [];
  @Input() errorMessage: string = '';
  @Input() columns: any[] = []; // 👈 Kolonları Page katmanından alıyoruz

  @Output() returnBook = new EventEmitter<number>();
  @Output() actionClick = new EventEmitter<any>(); // y-table aksiyonunu dışarı aktarmak için
}