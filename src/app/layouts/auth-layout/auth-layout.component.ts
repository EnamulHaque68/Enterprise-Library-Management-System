import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ToastContainerComponent } from '../../shared/components/toast/toast-container.component';

@Component({
  selector: 'app-auth-layout',
  standalone: true,
  imports: [CommonModule, RouterModule, ToastContainerComponent],
  template: `
    <div class="auth-wrapper">
      <div class="bg-scrim" aria-hidden="true"></div>

      <div class="auth-stage">
        <!-- Left Hero Showcase Panel -->
        <section class="auth-hero" aria-label="Platform highlights">
          <div class="hero-brand-row">
            <span class="hero-book-mark" aria-hidden="true">
              <svg viewBox="0 0 48 48" width="44" height="44" fill="none">
                <path d="M6 12C6 10.3 7.3 9 9 9C14.5 9 19.6 10.6 23 13.4V38.2C19.4 35.6 14.3 34.2 9 34.2C7.3 34.2 6 32.9 6 31.2V12Z" fill="rgba(74, 222, 128, 0.22)" stroke="#ffffff" stroke-width="2.2" stroke-linejoin="round"/>
                <path d="M42 12C42 10.3 40.7 9 39 9C33.5 9 28.4 10.6 25 13.4V38.2C28.6 35.6 33.7 34.2 39 34.2C40.7 34.2 42 32.9 42 31.2V12Z" fill="rgba(74, 222, 128, 0.22)" stroke="#ffffff" stroke-width="2.2" stroke-linejoin="round"/>
                <path d="M30 18H36M30 23H36" stroke="#86efac" stroke-width="2" stroke-linecap="round"/>
                <path d="M12 18H18M12 23H18" stroke="#ffffff" stroke-width="2" stroke-linecap="round"/>
                <path d="M4 37.5C11 37.5 18 39 24 42.5C30 39 37 37.5 44 37.5" stroke="#4ade80" stroke-width="2.2" stroke-linecap="round"/>
              </svg>
            </span>
            <h1 class="hero-title">Enterprise LMS</h1>
          </div>

          <p class="hero-subtitle">Multi-Tenant Library Management System</p>

          <div class="hero-divider" aria-hidden="true">
            <span class="hero-divider-accent"></span>
          </div>

          <div class="hero-features">
            <div class="feature-item">
              <span class="feature-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24" width="24" height="24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M2 5.5A2.5 2.5 0 0 1 4.5 3H11v16H4.5A2.5 2.5 0 0 0 2 21V5.5z"/>
                  <path d="M22 5.5A2.5 2.5 0 0 0 19.5 3H13v16h6.5a2.5 2.5 0 0 1 2.5 2V5.5z"/>
                </svg>
              </span>
              <span class="feature-label">Books &amp;<br>Materials</span>
            </div>

            <div class="feature-item">
              <span class="feature-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24" width="24" height="24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/>
                  <circle cx="9" cy="7" r="4"/>
                  <path d="M22 21v-2a4 4 0 0 0-3-3.87"/>
                  <path d="M16 3.13a4 4 0 0 1 0 7.75"/>
                </svg>
              </span>
              <span class="feature-label">Members<br>&amp; Users</span>
            </div>

            <div class="feature-item">
              <span class="feature-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24" width="24" height="24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
                  <polygon points="12 2 2 7 12 12 22 7 12 2"/>
                  <polyline points="2 12 12 17 22 12"/>
                  <polyline points="2 17 12 22 22 17"/>
                </svg>
              </span>
              <span class="feature-label">Circulation<br>&amp; Loans</span>
            </div>

            <div class="feature-item">
              <span class="feature-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24" width="24" height="24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
                  <line x1="6" y1="20" x2="6" y2="14"/>
                  <line x1="12" y1="20" x2="12" y2="8"/>
                  <line x1="18" y1="20" x2="18" y2="4"/>
                  <line x1="3" y1="20" x2="21" y2="20"/>
                </svg>
              </span>
              <span class="feature-label">Reports &amp;<br>Analytics</span>
            </div>
          </div>
        </section>

        <!-- Right Authentication Card -->
        <main class="auth-box">
          <!-- Subtle Top-Right Botanical Leaf Motif -->
          <svg class="leaf-corner" viewBox="0 0 120 96" aria-hidden="true">
            <path d="M120 0C92 4 72 22 68 48C94 46 114 26 120 0Z" fill="#84cc16" opacity="0.28"/>
            <path d="M120 22C102 25 89 37 86 55C103 53 116 40 120 22Z" fill="#22c55e" opacity="0.34"/>
            <path d="M96 0C78 12 68 28 67 48" fill="none" stroke="#15803d" stroke-width="1.2" opacity="0.35"/>
          </svg>

          <!-- Subtle Bottom Organic Sage Wave -->
          <svg class="wave-footer" viewBox="0 0 440 56" preserveAspectRatio="none" aria-hidden="true">
            <path d="M0 32C95 8 195 54 300 28C360 14 405 18 440 30V56H0Z" fill="#dcfce7" opacity="0.72"/>
            <path d="M0 44C120 24 220 56 340 34C385 26 418 30 440 38V56H0Z" fill="#bbf7d0" opacity="0.45"/>
          </svg>

          <div class="auth-brand">
            <span class="auth-books-emblem" aria-hidden="true">
              <svg viewBox="0 0 54 44" width="46" height="38" fill="none">
                <!-- Back red book -->
                <rect x="20" y="6" width="14" height="30" rx="2" fill="#ef4444"/>
                <rect x="20" y="10" width="14" height="3" fill="#fca5a5" opacity="0.7"/>
                <!-- Right blue book -->
                <rect x="31" y="9" width="13" height="28" rx="2" fill="#2563eb"/>
                <rect x="33" y="13" width="9" height="2.5" rx="1" fill="#93c5fd"/>
                <!-- Front green book -->
                <rect x="10" y="3" width="16" height="33" rx="2.5" fill="#22c55e"/>
                <rect x="13" y="8" width="10" height="3" rx="1" fill="#bbf7d0"/>
                <rect x="13" y="30" width="10" height="2.5" rx="1" fill="#15803d" opacity="0.45"/>
              </svg>
            </span>
            <h2 class="auth-title">Enterprise <span class="brand-accent">LMS</span></h2>
            <p class="auth-subtitle">Multi-Tenant Library Management System</p>
          </div>

          <div class="auth-content">
            <router-outlet></router-outlet>
          </div>
        </main>
      </div>

      <app-toast-container></app-toast-container>
    </div>
  `,
  styles: [`
    .auth-wrapper {
      position: relative;
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: 100vh;
      background-color: #143622;
      background-image: url('/images/auth-library-bg.jpg');
      background-position: center center;
      background-size: cover;
      background-repeat: no-repeat;
      padding: clamp(1rem, 3vw, 2.5rem);
      overflow-x: hidden;
    }

    .bg-scrim {
      position: absolute;
      inset: 0;
      background: linear-gradient(
        90deg,
        rgba(8, 28, 17, 0.56) 0%,
        rgba(10, 34, 21, 0.44) 45%,
        rgba(10, 34, 21, 0.18) 100%
      );
      pointer-events: none;
    }

    .auth-stage {
      position: relative;
      z-index: 1;
      width: 100%;
      max-width: 1160px;
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: clamp(2rem, 5vw, 5rem);
    }

    .auth-hero {
      flex: 1 1 auto;
      max-width: 540px;
      color: #ffffff;
      text-shadow: 0 2px 14px rgba(0, 0, 0, 0.45);
    }

    .hero-brand-row {
      display: flex;
      align-items: center;
      gap: 0.9rem;
      margin-bottom: 0.5rem;
    }

    .hero-book-mark {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
    }

    .hero-title {
      font-size: clamp(2rem, 3.2vw, 2.65rem);
      font-weight: 800;
      letter-spacing: -0.02em;
      color: #ffffff;
      margin: 0;
      line-height: 1.1;
    }

    .hero-subtitle {
      font-size: clamp(1rem, 1.35vw, 1.18rem);
      font-weight: 400;
      color: rgba(255, 255, 255, 0.92);
      margin: 0 0 1.4rem 0;
    }

    .hero-divider {
      position: relative;
      height: 1px;
      background: rgba(255, 255, 255, 0.35);
      margin-bottom: 1.75rem;
    }

    .hero-divider-accent {
      position: absolute;
      left: 0;
      top: -1px;
      width: 68px;
      height: 3px;
      border-radius: 9999px;
      background: #4ade80;
    }

    .hero-features {
      display: grid;
      grid-template-columns: repeat(4, minmax(90px, 1fr));
      gap: 1.25rem;
    }

    .feature-item {
      display: flex;
      flex-direction: column;
      align-items: center;
      text-align: center;
      gap: 0.55rem;
      color: rgba(255, 255, 255, 0.95);
    }

    .feature-icon {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 42px;
      height: 42px;
      border-radius: 10px;
      background: rgba(255, 255, 255, 0.12);
      border: 1px solid rgba(255, 255, 255, 0.22);
      backdrop-filter: blur(4px);
    }

    .feature-label {
      font-size: 0.8rem;
      font-weight: 500;
      line-height: 1.3;
    }

    .auth-box {
      position: relative;
      flex: 0 0 auto;
      width: 100%;
      max-width: 440px;
      background: rgba(255, 255, 255, 0.97);
      border-radius: 20px;
      box-shadow: 0 24px 60px rgba(5, 26, 15, 0.35), 0 0 0 1px rgba(255, 255, 255, 0.65);
      padding: 2.35rem 2.25rem 2.65rem;
      overflow: hidden;
    }

    .leaf-corner {
      position: absolute;
      top: 0;
      right: 0;
      width: 120px;
      height: 96px;
      pointer-events: none;
    }

    .wave-footer {
      position: absolute;
      left: 0;
      right: 0;
      bottom: 0;
      width: 100%;
      height: 48px;
      pointer-events: none;
    }

    .auth-brand {
      position: relative;
      z-index: 2;
      text-align: center;
      margin-bottom: 1.6rem;
    }

    .auth-books-emblem {
      display: inline-flex;
      justify-content: center;
      margin-bottom: 0.45rem;
    }

    .auth-title {
      font-size: 1.55rem;
      font-weight: 800;
      color: #1e293b;
      margin: 0;
      letter-spacing: -0.02em;
    }

    .brand-accent {
      color: #22c55e;
    }

    .auth-subtitle {
      font-size: 0.8rem;
      color: #64748b;
      margin: 0.25rem 0 0 0;
    }

    .auth-content {
      position: relative;
      z-index: 2;
    }

    @media (max-width: 960px) {
      .auth-stage {
        flex-direction: column;
        justify-content: center;
        gap: 2rem;
      }

      .auth-hero {
        text-align: center;
        max-width: 520px;
      }

      .hero-brand-row {
        justify-content: center;
      }

      .hero-divider-accent {
        left: 50%;
        transform: translateX(-50%);
      }
    }

    @media (max-width: 540px) {
      .hero-features {
        grid-template-columns: repeat(2, 1fr);
      }

      .auth-box {
        padding: 1.85rem 1.4rem 2.25rem;
      }
    }
  `]
})
export class AuthLayoutComponent {}
