import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { YTableComponent } from '../y-table/y-table';

@Component({
  selector: 'app-student-list-ui',
  standalone: true,
  imports: [CommonModule, YTableComponent],
  templateUrl: './student-list-ui.html'
})
export class StudentListUiComponent {
  @Input() students: any[] = [];
  @Input() errorMessage: string = '';
  @Input() columns: any[] = []; // 👈 Bu satır eksikti, ekliyoruz
}