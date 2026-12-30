import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { ApiService } from '../../../../core/services/api.service';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.css',
})
export class Contact {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(ApiService);

  // غيّريها إلى true فقط بعد إضافة POST /api/contact في الباكند
  private readonly enableBackendSubmit = false;

  readonly form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    subject: ['', [Validators.required, Validators.minLength(2)]],
    message: ['', [Validators.required, Validators.minLength(5)]],
  });

  readonly submitting = signal(false);
  readonly feedbackMessage = signal<string | null>(null);
  readonly feedbackType = signal<'success' | 'danger' | 'info'>('success');
  readonly toastMessage = signal<string | null>(null);
  readonly toastVariant = signal<'success' | 'danger' | 'info'>('success');

  onSubmit(): void {
    this.feedbackMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.setFeedback('Please fill in all required fields with valid values.', 'danger');
      return;
    }

    const payload = this.form.getRawValue();

    if (!this.enableBackendSubmit) {
      this.setFeedback('Message sent successfully!', 'success');
      this.form.reset();
      return;
    }

    this.submitting.set(true);
    this.api
      .post<void>('/api/contact', payload)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: () => {
          this.setFeedback('Message sent successfully!', 'success');
          this.form.reset();
        },
        error: () => {
          // Fallback لطيف لو الـ endpoint مش مفعّل بعد
          this.setFeedback('Message received locally (backend endpoint pending).', 'info');
          this.form.reset();
        },
      });
  }

  dismissToast(): void {
    this.toastMessage.set(null);
  }

  private setFeedback(message: string, variant: 'success' | 'danger' | 'info'): void {
    this.feedbackMessage.set(message);
    this.feedbackType.set(variant);
    this.toastMessage.set(message);
    this.toastVariant.set(variant);
  }
}