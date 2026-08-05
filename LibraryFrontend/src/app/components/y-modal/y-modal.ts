import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'y-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './y-modal.html'
})
export class YModalComponent {
  @Input() isOpen: boolean = false;
  @Output() close = new EventEmitter<void>();
}