import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PurchaseService } from '../../services/purchase.service';
import { BookService } from '../../services/book.service';
import { AlertService } from '../../services/alert.service';
import { PurchaseDetail } from '../../models/purchase.model';
import { Book } from '../../models/book.model';
import { PurchaseAddUiComponent } from '../../components/purchase-add-ui/purchase-add-ui';
import { PurchaseListUiComponent } from '../../components/purchase-list-ui/purchase-list-ui';

@Component({
  selector: 'app-purchase-page',
  standalone: true,
  imports: [
    CommonModule,
    PurchaseListUiComponent,
    PurchaseAddUiComponent
  ],
  templateUrl: './purchase-page.html',
})
export class PurchasePageComponent implements OnInit {
  purchases: PurchaseDetail[] = [];
  books: Book[] = [];

  constructor(
    private purchaseService: PurchaseService,
    private bookService: BookService,
    private alertService: AlertService
  ) {}

  ngOnInit(): void {
    this.loadPurchases();
    this.loadBooks();
  }

  loadPurchases() {
    this.purchaseService.getPurchases().subscribe((res: any) => {
      if (res.success) {
        this.purchases = res.data;
      }
    });
  }

  loadBooks() {
    this.bookService.getBooks().subscribe((res: any) => {
      this.books = Array.isArray(res) ? res : res.data;
    });
  }

  handleAddPurchase(purchaseData: any) {
    this.purchaseService.addPurchase(purchaseData).subscribe((res: any) => {
      if (res.success) {
        this.alertService.success(res.message);
        this.loadPurchases();
      } else {
        this.alertService.error(res.message);
      }
    });
  }
}