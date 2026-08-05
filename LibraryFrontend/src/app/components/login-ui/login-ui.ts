import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LibraryService } from '../../services/library.service';
import { YButtonComponent } from '../y-button/y-button';

@Component({
  selector: 'app-login-ui',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink,YButtonComponent],  // 🔑 YButtonComponent'i buraya ekledik
  templateUrl: './login-ui.html',     // 🔑 HTML dosyasını buraya bağladık
  styleUrl: './login-ui.scss'          // 🔑 Varsa stil dosyasını bağladık
})
export class LoginUiComponent {
  @Input() credentials = { email: '', password: '' };
  @Input() errorMessage: string = '';

  @Output() onLoginSubmit = new EventEmitter<any>();

  submitLogin() {
    this.onLoginSubmit.emit(this.credentials);
  }
}