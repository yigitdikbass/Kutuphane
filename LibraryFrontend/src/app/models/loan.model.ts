export interface Loan {
  id: number;
  bookId: number;
  studentId: number;
  loanDate: string;
  returnDate?: string | null;
  dueDate?: string | null;
}