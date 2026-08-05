import { DashboardPageComponent } from './pages/dashboard-page/dashboard-page';
import { BookListPageComponent } from './pages/book-list-page/book-list-page';
import { BookAddPageComponent } from './pages/book-add-page/book-add-page';
import { StudentListPageComponent } from './pages/student-list-page/student-list-page';
import { LoanListPageComponent } from './pages/loan-list-page/loan-list-page';
import { LoginPageComponent } from './pages/login-page/login-page';
import { RegisterPageComponent } from './pages/register-page/register-page';
import { Routes } from '@angular/router';
import { PurchasePageComponent } from './pages/purchase-page/purchase-page';
import { ChatUiComponent } from './components/chat-ui/chat-ui';
import { MyLoansPageComponent } from './pages/my-loans-page/my-loans-page';
import { DashboardUiComponent } from './components/dashboard-ui/dashboard-ui';
import { WishlistComponent } from './pages/wishlist/wishlist';

export const routes: Routes = [
  { path: 'login', component: LoginPageComponent },
  { path: 'register', component: RegisterPageComponent },
  
  { 
    path: 'dashboard', 
    component: DashboardUiComponent, // 🔑 Ana iskelet (İçinde y-sidebar ve router-outlet var)
    children: [
      { path: '', component: DashboardPageComponent }, // 🔑 /dashboard olunca açılacak popüler kitaplar ana sayfası
      { path: 'books', component: BookListPageComponent },
      { path: 'books/add', component: BookAddPageComponent },
      { path: 'students', component: StudentListPageComponent },
      { path: 'loans', component: LoanListPageComponent },
      { path: 'purchases', component: PurchasePageComponent },
      { path: 'chat', component: ChatUiComponent },
      { path: 'my-loans', component: MyLoansPageComponent },
      { path: 'wishlists', component: WishlistComponent }
    ]
  },
  { path: '', redirectTo: 'login', pathMatch: 'full' }
];