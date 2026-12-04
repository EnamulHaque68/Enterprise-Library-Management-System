import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '../../shared/components/button/button.component';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="error-page">
      <div class="error-code">404</div>
      <h1 class="error-title">Page Not Found</h1>
      <p class="error-description">
        The page you are looking for does not exist, has been removed, or is temporarily unavailable.
      </p>
      <div class="error-actions">
        <a routerLink="/" class="btn-home">Return to Home</a>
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
      color: var(--color-primary);
      line-height: 1;
      letter-spacing: -0.05em;
    }
    .error-title {
      font-size: var(--font-size-2xl);
      margin: var(--space-3) 0 var(--space-2);
    }
    .error-description {
      font-size: var(--font-size-sm);
      color: var(--color-text-muted);
      max-width: 440px;
      line-height: 1.6;
    }
    .error-actions {
      margin-top: var(--space-6);
    }
    .btn-home {
      display: inline-block;
      background-color: var(--color-primary);
      color: #ffffff;
      padding: var(--space-2) var(--space-5);
      border-radius: var(--radius-md);
      font-weight: 500;
      text-decoration: none;
      &:hover { background-color: var(--color-primary-hover); text-decoration: none; }
    }
  `]
})
export class NotFoundComponent {}
