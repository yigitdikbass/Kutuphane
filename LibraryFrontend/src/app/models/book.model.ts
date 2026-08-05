export interface Book {
  id: number;
  title: string;
  author: string;
  description?: string;
  imageUrl?: string;
  isAvailable: boolean;
  totalPurchased: number;
  totalBorrowed: number;
  currentStock: number; // Artık doğrudan buradan okunabilir
  categoryId: number; // Kategori ID'si
}