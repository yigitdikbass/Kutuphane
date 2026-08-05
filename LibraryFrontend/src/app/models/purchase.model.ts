export interface PurchaseDetail {
  id: number;
  bookId: number;
  bookTitle: string;
  quantity: number;
  supplier: string;
  purchaseDate: string;
}

export interface PurchaseCreate {
  bookId: number;
  quantity: number;
  supplier: string;
}