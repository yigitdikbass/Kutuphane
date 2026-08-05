import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { YButtonComponent } from '../y-button/y-button';

@Component({
  selector: 'y-table',
  standalone: true,
  imports: [CommonModule, YButtonComponent],
  templateUrl: './y-table.html'
})
export class YTableComponent {
  @Input() columns: { header: string, field: string }[] = [];
  @Input() data: any[] = [];
  @Input() showAction: boolean = false;
  @Input() actionButtonText: string = 'İşlem Yap';
  
  // Yeni eklediğimiz renk inputu (Varsayılan olarak gri #e2e8f0 kalabilir)
  @Input() headerBackgroundColor: string = '#e2e8f0'; 

  @Output() actionClick = new EventEmitter<any>();

  onActionClick(row: any) {
    this.actionClick.emit(row);
  }
}