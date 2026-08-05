import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'y-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './y-button.html'
})
export class YButtonComponent {
  @Input() type: 'button' | 'submit' | 'reset' = 'button';
  @Input() disabled: boolean = false;
  @Input() backgroundColor: string = '#2563eb'; // <-- Dışarıdan renk almak için input ekledik (Varsayılan: Mavi)
  @Output() onClick = new EventEmitter<Event>();
}