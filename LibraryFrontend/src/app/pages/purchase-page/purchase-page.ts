import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LibraryService } from '../../services/library.service';
import { PurchaseDetail } from '../../models/purchase.model';
import { Book } from '../../models/book.model';
// UI bileşenlerini buraya import ediyoruz:
// Dosyaların projedeki konumuna göre yukarı çıkma (../) miktarını ayarlıyoruz:
import { PurchaseAddUiComponent } from '../../components/purchase-add-ui/purchase-add-ui';
import { PurchaseListUiComponent } from '../../components/purchase-list-ui/purchase-list-ui';

@Component({
  selector: 'app-purchase-page',
  standalone: true, // Eğer standalone yapısındaysa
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

  constructor(private libraryService: LibraryService) {}

  ngOnInit(): void {
    this.loadPurchases();
    this.loadBooks();
  }

  loadPurchases() {
    this.libraryService.getPurchases().subscribe((res: any) => {
      if (res.success) {
        this.purchases = res.data;
      }
    });
  }

  loadBooks() {
    this.libraryService.getBooks().subscribe((res: any) => {
      this.books = Array.isArray(res) ? res : res.data;
    });
  }

  handleAddPurchase(purchaseData: any) {
    this.libraryService.addPurchase(purchaseData).subscribe((res: any) => {
      if (res.success) {
        alert(res.message);
        this.loadPurchases();
      } else {
        alert(res.message);
      }
    });
  }
}