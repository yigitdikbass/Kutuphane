import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { LibraryService } from '../../services/library.service';
import { LoginUiComponent } from '../../components/login-ui/login-ui';
import { getRoleFromToken } from '../../utils/jwt.helper';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [CommonModule, LoginUiComponent],
  templateUrl: './login-page.html' // 🔑 HTML dosyasını buraya bağladık
})
export class LoginPageComponent {
  credentials = { email: '', password: '' };
  errorMessage = '';

  constructor(private libraryService: LibraryService, private router: Router) {}

  handleLogin(credentials: any) {
    this.libraryService.login(credentials).subscribe({
      next: (response: any) => {
        const tokenData = response.token || response.data?.token;

        if (tokenData) {
          const tokenString = tokenData.tokenString || tokenData;
          localStorage.setItem('token', typeof tokenString === 'string' ? tokenString : tokenString.tokenString);
        } else {
          localStorage.setItem('token', response);
        }

        // Rolü artık hardcoded email kontrolüyle değil, token'ın içindeki
        // gerçek "role" claim'inden okuyoruz (backend JwtHelper bunu ekliyor).
        const userRole = getRoleFromToken() || 'Student';
        localStorage.setItem('role', userRole);

        // 👉 BURASI: Giriş yapılan e-postayı tarayıcıda saklıyoruz
        localStorage.setItem('userEmail', credentials.email);

        this.router.navigate(['/dashboard/books']);
      },
      error: (err) => {
        console.error('Giriş başarısız:', err);
        this.errorMessage = 'E-posta veya şifre hatalı!';
      }
    });
  }
}