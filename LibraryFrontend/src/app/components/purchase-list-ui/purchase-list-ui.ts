import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PurchaseDetail } from '../../models/purchase.model';
import { YTableComponent } from '../y-table/y-table'; // y-table'ın kendi yolu

@Component({
  selector: 'app-purchase-list-ui',
  standalone: true,
  imports: [CommonModule, YTableComponent],
  templateUrl: './purchase-list-ui.html',
})
export class PurchaseListUiComponent {
  @Input() purchases: PurchaseDetail[] = [];
}