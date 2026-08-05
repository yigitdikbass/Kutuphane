import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { YButtonComponent } from '../y-button/y-button';
import { YInputComponent } from '../y-input/y-input';

@Component({
  selector: 'app-book-add-ui',
  standalone: true,
  imports: [CommonModule, FormsModule, YButtonComponent, YInputComponent],
  templateUrl: './book-add-ui.html'
})
export class BookAddUiComponent {
  @Input() book: any = {};
  @Input() categories: any[] = []; 
  @Output() save = new EventEmitter<void>();
  @Output() fileSelected = new EventEmitter<any>();
  @Output() contentFileSelected = new EventEmitter<any>(); // 👈 Eklendi
}