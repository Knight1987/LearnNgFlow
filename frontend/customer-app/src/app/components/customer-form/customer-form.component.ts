import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { Customer } from '../../models/models';
import { CustomerService } from '../../services/customer.service';

@Component({
  selector: 'app-customer-form',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './customer-form.component.html',
})
export class CustomerFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private service = inject(CustomerService);

  customers = signal<Customer[]>([]);
  success = signal<string | null>(null);
  error = signal<string | null>(null);
  saving = signal(false);

  // Steps 1-2: form + client-side validation
  form = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    lastName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(150)]],
    phone: ['', [Validators.pattern(/^\+?[0-9\s\-]{7,15}$/)]],
  });

  ngOnInit() { this.load(); }

  load() {
    this.service.getAll().subscribe({
      next: list => this.customers.set(list),
      error: () => this.error.set('Could not load customers.'),
    });
  }

  invalid(name: keyof typeof this.form.controls) {
    const c = this.form.controls[name];
    return c.invalid && (c.touched || c.dirty);
  }

  // Step 3: component calls service
  submit() {
    this.success.set(null);
    this.error.set(null);
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }

    this.saving.set(true);
    const v = this.form.getRawValue();
    this.service.create({ ...v, phone: v.phone || null }).subscribe({
      // Step 11: subscribe to response and update UI
      next: created => {
        this.saving.set(false);
        this.success.set(`Customer "${created.firstName} ${created.lastName}" saved (id ${created.id}).`);
        this.form.reset();
        this.customers.update(l => [created, ...l]);
      },
      error: (e: HttpErrorResponse) => {
        this.saving.set(false);
        if (e.status === 400 && e.error?.errors) {
          // map server-side model validation errors onto form controls
          for (const [key, msgs] of Object.entries<string[]>(e.error.errors)) {
            const ctrl = this.form.get(key.charAt(0).toLowerCase() + key.slice(1));
            ctrl?.setErrors({ server: msgs[0] });
            ctrl?.markAsTouched();
          }
          this.error.set('Please correct the highlighted fields.');
        } else {
          this.error.set(e.error?.detail ?? e.error?.title ?? 'Unexpected error. Is the API running?');
        }
      },
    });
  }
}
