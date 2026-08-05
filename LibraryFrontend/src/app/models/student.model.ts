export interface Student {
  id: number;
  userId: number; // 🔑 Backend'deki User tablosu ilişkisi için eklendi
  firstName: string;
  lastName: string;
  email: string;
  registrationDate: string; // veya Date
  role?: string; // Opsiyonel rol bilgisi ("Student")
}