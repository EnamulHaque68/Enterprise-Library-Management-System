import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-forbidden',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="error-page">
      <div class="error-code">403</div>
      <h1 class="error-title">Access Forbidden</h1>
      <p class="error-description">
        You do not have the required permissions or branch scope to view this section.
      </p>
      <div class="error-actions">
        <a routerLink="/" class="btn-primary">Return to Safety</a>
      </div>
    </div>
  `,
  styles: [`
    .error-page {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      min-height: 60vh;
      text-align: center;
      padding: var(--space-8);
    }
    .error-code {
      font-size: 6rem;
      font-weight: 800;
      color: var(--color-danger);
      line-height: 1;
    }
    .error-title {
      font-size: var(--font-size-2xl);
      margin: var(--space-3) 0 var(--space-2);
    }
    .error-description {
      font-size: var(--font-size-sm);
      color: var(--color-text-muted);
      max-width: 440px;
    }
    .error-actions { margin-top: var(--space-6); }
    .btn-primary {
      display: inline-block;
      background-color: var(--color-primary);
      color: #ffffff;
      padding: var(--space-2) var(--space-5);
      border-radius: var(--radius-md);
      text-decoration: none;
    }
  `]
})
export class ForbiddenComponent {}
