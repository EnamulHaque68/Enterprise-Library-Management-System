import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ModalComponent } from '../modal/modal.component';
import { ButtonComponent } from '../button/button.component';

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  imports: [CommonModule, ModalComponent, ButtonComponent],
  template: `
    <app-modal [isOpen]="isOpen" [title]="title" size="sm" (closed)="onCancel()">
      <p class="confirm-message">{{ message }}</p>
      <div modal-footer class="confirm-actions">
        <app-button variant="outline" (click)="onCancel()">{{ cancelText }}</app-button>
        <app-button [variant]="isDanger ? 'danger' : 'primary'" (click)="onConfirm()">
          {{ confirmText }}
        </app-button>
      </div>
    </app-modal>
  `,
  styles: [`
    .confirm-message {
      font-size: var(--font-size-sm);
      color: var(--color-text-main);
      line-height: 1.6;
    }
    .confirm-actions {
      display: flex;
      gap: var(--space-2);
    }
  `]
})
export class ConfirmDialogComponent {
  @Input() isOpen = false;
  @Input() title = 'Confirm Action';
  @Input() message = 'Are you sure you want to proceed?';
  @Input() confirmText = 'Confirm';
  @Input() cancelText = 'Cancel';
  @Input() isDanger = false;

  @Output() confirmed = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();

  onConfirm(): void { this.confirmed.emit(); }
  onCancel(): void { this.cancelled.emit(); }
}
