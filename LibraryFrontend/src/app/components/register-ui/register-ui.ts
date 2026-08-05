import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { YButtonComponent } from '../y-button/y-button';

@Component({
  selector: 'app-register-ui',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, YButtonComponent],
  templateUrl: './register-ui.html'
})
export class RegisterUiComponent {
  @Input() model = { firstName: '', lastName: '', email: '', password: '' };
  @Input() errorMessage: string = '';

  @Output() onRegisterSubmit = new EventEmitter<any>();

  submitRegister() {
    this.onRegisterSubmit.emit(this.model);
  }
}