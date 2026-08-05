import { Component, EventEmitter, Input, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-purchase-add-ui',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './purchase-add-ui.html'
})
export class PurchaseAddUiComponent implements OnInit {
  @Input() books: any[] = [];
  @Output() onAdd = new EventEmitter<any>();

  purchaseForm!: FormGroup;

  constructor(private fb: FormBuilder) {}

  ngOnInit(): void {
    this.purchaseForm = this.fb.group({
      bookId: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      supplier: ['', Validators.required]
    });
  }

  submitForm() {
    if (this.purchaseForm.valid) {
      this.onAdd.emit(this.purchaseForm.value);
      this.purchaseForm.reset({ quantity: 1, bookId: '' });
    }
  }
}