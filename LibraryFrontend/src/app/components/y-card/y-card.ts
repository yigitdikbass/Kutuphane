import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'y-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './y-card.html'
})
export class YCardComponent {
  @Input() title: string = '';
}