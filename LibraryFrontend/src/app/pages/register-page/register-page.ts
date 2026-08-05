import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { LibraryService } from '../../services/library.service';
import { RegisterUiComponent } from '../../components/register-ui/register-ui';

@Component({
  selector: 'app-register-page',
  standalone: true,
  imports: [CommonModule, RegisterUiComponent],
  templateUrl: './register-page.html'
})
export class RegisterPageComponent {
  model = {
    firstName: '',
    lastName: '',
    email: '',
    password: ''
  };
  errorMessage = '';

  constructor(private libraryService: LibraryService, private router: Router) {}

  handleRegister(formData: any) {
    this.libraryService.addStudent(formData).subscribe({
      next: (response: any) => {
        alert('Kayıt başarılı! Giriş sayfasına yönlendiriliyorsunuz.');
        this.router.navigate(['/login']);
      },
      error: (err) => {
        console.error('Kayıt hatası detayları:', err);
        if (err.error && err.error.errors) {
          const validationErrors = err.error.errors;
          let errorMessages = '';
          for (const key in validationErrors) {
            if (validationErrors.hasOwnProperty(key)) {
              errorMessages += `${key}: ${validationErrors[key].join(', ')}\n`;
            }
          }
          this.errorMessage = errorMessages;
        } else {
          this.errorMessage = err.error?.message || 'Kayıt olurken bir hata oluştu.';
        }
      }
    });
  }
}