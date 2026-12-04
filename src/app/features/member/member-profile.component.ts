import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { ToastService } from '../../core/services/toast.service';
import { MemberProfileDto } from '../../core/models/member-portal.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';

@Component({
  selector: 'app-member-profile',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterModule, LoadingSpinnerComponent, AlertComponent],
  template: `
    <div class="profile-page">
      <!-- Loading State -->
      <div *ngIf="loading" class="loading-wrap">
        <app-loading-spinner text="Loading your patron profile..."></app-loading-spinner>
      </div>

      <!-- Error State -->
      <app-alert *ngIf="error" type="danger" [dismissible]="false">
        {{ error }}
      </app-alert>

      <div *ngIf="!loading && profile as p" class="profile-content">
        <!-- Top Page Header Bar -->
        <div class="page-header-row">
          <div>
            <h2>My Patron Profile</h2>
            <p class="subtitle">Review your membership details, update your information, and manage your library account.</p>
          </div>
          <button type="button" class="btn-outline-edit" (click)="toggleEditMode()">
            <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
              <path d="M12 20h9"/>
              <path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"/>
            </svg>
            <span>{{ editing ? 'Close Editor' : 'Edit Profile' }}</span>
          </button>
        </div>

        <!-- Hero Profile Banner Card -->
        <section class="hero-banner-card">
          <div class="hero-bg-art" aria-hidden="true"></div>

          <div class="hero-main">
            <div class="hero-identity">
              <div class="avatar-wrap">
                <img
                  [src]="avatarUrl"
                  [alt]="p.fullName"
                  (error)="onAvatarError()"
                  class="avatar-img"
                />
                <button
                  type="button"
                  class="avatar-cam-btn"
                  title="Upload custom profile photo"
                  aria-label="Change profile photo"
                  (click)="photoInput.click()">
                  <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M23 19a2 2 0 0 1-2 2H3a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h4l2-3h6l2 3h4a2 2 0 0 1 2 2z"/>
                    <circle cx="12" cy="13" r="4"/>
                  </svg>
                </button>
                <input
                  #photoInput
                  type="file"
                  accept="image/*"
                  hidden
                  (change)="onPhotoSelected($event)"
                />
              </div>

              <div class="identity-text">
                <h3>{{ p.fullName }}</h3>
                <div class="member-id-line">
                  <span>Member ID: <strong>{{ p.membershipNumber }}</strong></span>
                  <button
                    type="button"
                    class="copy-btn"
                    title="Copy Member ID"
                    aria-label="Copy Member ID"
                    (click)="copyMemberId(p.membershipNumber)">
                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2">
                      <rect x="9" y="9" width="13" height="13" rx="2" ry="2"/>
                      <path d="M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1"/>
                    </svg>
                  </button>
                </div>
                <span class="verified-pill">
                  <svg viewBox="0 0 24 24" width="13" height="13" fill="currentColor" aria-hidden="true">
                    <path d="M12 2L4 5v6.09c0 5.05 3.41 9.76 8 10.91 4.59-1.15 8-5.86 8-10.91V5l-8-3zm-1.06 13.54L7.4 12l1.41-1.41 2.12 2.12 4.24-4.24 1.41 1.41-5.64 5.66z"/>
                  </svg>
                  Verified Member
                </span>
              </div>
            </div>

            <div class="hero-dates-block">
              <span class="active-member-pill" [class.inactive]="p.status !== 'Active'">
                <span class="dot"></span>
                {{ p.status }} Member
              </span>
              <div class="hero-date-row">
                <span class="date-ico">📅</span>
                <span>Member Since: <strong>{{ p.membershipStartDate | date:'mediumDate' }}</strong></span>
              </div>
              <div class="hero-date-row">
                <span class="date-ico">📅</span>
                <span>Valid Until: <strong>{{ p.membershipExpiryDate | date:'mediumDate' }}</strong></span>
              </div>
            </div>
          </div>
        </section>

        <!-- Inline Quick Editor Drawer (when Edit Profile or Edit clicked) -->
        <section class="surface-card edit-panel" *ngIf="editing">
          <div class="card-top-row">
            <div>
              <h3>Update Contact &amp; Mailing Details</h3>
              <p class="muted-sm">Update your phone number and residential address below. Institutional identity fields are managed by library staff.</p>
            </div>
            <button type="button" class="link-muted" (click)="cancelEdit()">Cancel</button>
          </div>

          <form [formGroup]="profileForm" (ngSubmit)="onSubmit()" class="edit-form-grid">
            <div class="field-group">
              <label for="phoneNumber">Phone Number</label>
              <input
                id="phoneNumber"
                type="tel"
                formControlName="phoneNumber"
                placeholder="+880 1712-345678"
                class="form-control"
              />
            </div>

            <div class="field-group field-span">
              <label for="address">Mailing / Present Address</label>
              <textarea
                id="address"
                rows="2"
                formControlName="address"
                placeholder="House #, Road #, Area, City, Bangladesh"
                class="form-control"
              ></textarea>
            </div>

            <div class="edit-actions">
              <button type="button" class="btn-cancel" (click)="cancelEdit()">Cancel</button>
              <button type="submit" class="btn-save-green" [disabled]="saving || profileForm.invalid">
                {{ saving ? 'Saving Changes...' : 'Save Profile Changes' }}
              </button>
            </div>
          </form>
        </section>

        <!-- Middle Band: Left Emerald Membership Card + Right Stats & Detail Cards -->
        <section class="middle-grid">
          <!-- Left Emerald Digital Library Card -->
          <div class="emerald-card">
            <svg class="card-leaves" viewBox="0 0 120 100" aria-hidden="true">
              <path d="M120 0C92 6 70 28 65 56C95 52 115 30 120 0Z" fill="#84cc16" opacity="0.34"/>
              <path d="M120 26C100 30 85 45 81 66C101 63 116 46 120 26Z" fill="#4ade80" opacity="0.3"/>
            </svg>

            <div class="ecard-head">
              <span class="ecard-emblem" aria-hidden="true">
                <svg viewBox="0 0 36 36" width="32" height="32" fill="none">
                  <path d="M5 10C5 8.8 6 7.8 7.2 7.8C11.4 7.8 15.2 9 17.5 11.2V28.2C15 26.4 11.3 25.4 7.2 25.4C6 25.4 5 24.4 5 23.2V10Z" fill="#4ade80" fill-opacity="0.35" stroke="#bbf7d0" stroke-width="1.6"/>
                  <path d="M31 10C31 8.8 30 7.8 28.8 7.8C24.6 7.8 20.8 9 18.5 11.2V28.2C21 26.4 24.7 25.4 28.8 25.4C30 25.4 31 24.4 31 23.2V10Z" fill="#4ade80" fill-opacity="0.35" stroke="#bbf7d0" stroke-width="1.6"/>
                </svg>
              </span>
              <div>
                <div class="ecard-brand">Enterprise LMS</div>
                <div class="ecard-sub">Library Membership Card</div>
              </div>
            </div>

            <div class="ecard-holder">
              <div class="ecard-name">{{ p.fullName }}</div>
              <div class="ecard-num">{{ p.membershipNumber }}</div>
            </div>

            <div class="ecard-barcode-box">
              <div class="barcode-bars" aria-hidden="true">
                <span></span><span class="w2"></span><span></span><span class="w3"></span><span></span>
                <span class="w2"></span><span></span><span></span><span class="w2"></span><span class="w3"></span>
                <span></span><span class="w2"></span><span></span><span class="w2"></span><span></span>
                <span class="w3"></span><span></span><span class="w2"></span><span></span><span></span>
                <span class="w2"></span><span></span><span class="w3"></span><span></span><span class="w2"></span>
              </div>
              <div class="barcode-code">{{ p.primaryCardBarcode || p.cards[0]?.barcode || p.membershipNumber }}</div>
            </div>

            <div class="ecard-foot">
              <div>
                <span class="ecard-lbl">Category</span>
                <span class="ecard-val">{{ p.membershipTypeName }}</span>
              </div>
              <div>
                <span class="ecard-lbl">Expires</span>
                <span class="ecard-val">{{ p.membershipExpiryDate | date:'mediumDate' }}</span>
              </div>
              <span class="ecard-status" [class.active]="p.status === 'Active'">{{ p.status }}</span>
            </div>
          </div>

          <!-- Right Column: 3 KPI Tiles + 2 Info Cards -->
          <div class="right-stack">
            <!-- 3 Summary KPI Tiles -->
            <div class="stats-trio">
              <div class="stat-tile">
                <div class="stat-icon-box">📖</div>
                <div>
                  <div class="stat-num">{{ formatTwoDigits(booksBorrowedCount) }}</div>
                  <div class="stat-lbl">Books Borrowed</div>
                </div>
              </div>
              <div class="stat-tile">
                <div class="stat-icon-box">🔖</div>
                <div>
                  <div class="stat-num">{{ formatTwoDigits(activeLoansCount) }}</div>
                  <div class="stat-lbl">Active Loans</div>
                </div>
              </div>
              <div class="stat-tile">
                <div class="stat-icon-box">📅</div>
                <div>
                  <div class="stat-num">{{ p.membershipExpiryDate | date:'yyyy' }}</div>
                  <div class="stat-lbl">Valid Until</div>
                </div>
              </div>
            </div>

            <!-- Dual Info Cards -->
            <div class="dual-info-grid">
              <!-- Personal Information -->
              <div class="surface-card">
                <div class="card-top-row">
                  <h4>👤 Personal Information</h4>
                  <button type="button" class="edit-link" (click)="openEditMode()">✎ Edit</button>
                </div>
                <div class="kv-list">
                  <div class="kv-row">
                    <span class="kv-key">Full Name</span>
                    <span class="kv-val">{{ p.fullName }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Email Address</span>
                    <span class="kv-val">{{ p.email }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Phone Number</span>
                    <span class="kv-val">{{ p.phoneNumber || 'Not specified' }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Date of Birth</span>
                    <span class="kv-val">{{ p.dateOfBirth ? (p.dateOfBirth | date:'mediumDate') : 'Not provided' }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Username</span>
                    <span class="kv-val">{{ p.username }}</span>
                  </div>
                </div>
              </div>

              <!-- Membership Information -->
              <div class="surface-card">
                <div class="card-top-row">
                  <h4>🪪 Membership Information</h4>
                </div>
                <div class="kv-list">
                  <div class="kv-row">
                    <span class="kv-key">Member ID</span>
                    <span class="kv-val">{{ p.membershipNumber }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Patron Category</span>
                    <span class="kv-val">{{ p.membershipTypeName }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Home Branch</span>
                    <span class="kv-val">{{ p.branchName || 'Main Campus Branch' }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Institution</span>
                    <span class="kv-val">{{ p.institutionName || 'Central Metropolitan University' }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Member Since</span>
                    <span class="kv-val">{{ p.membershipStartDate | date:'mediumDate' }}</span>
                  </div>
                  <div class="kv-row">
                    <span class="kv-key">Valid Until</span>
                    <span class="kv-val">{{ p.membershipExpiryDate | date:'mediumDate' }}</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </section>

        <!-- Bottom Row: Address, Registered Library Cards, Account Security -->
        <section class="bottom-trio-grid">
          <!-- Address Information -->
          <div class="surface-card">
            <div class="card-top-row">
              <h4>📍 Address Information</h4>
              <button type="button" class="edit-link" (click)="openEditMode()">✎ Edit</button>
            </div>
            <div class="address-box highlight">
              <div class="addr-title">🏠 Mailing / Present Address</div>
              <div class="addr-text">{{ p.address || 'No mailing address recorded. Click Edit to add.' }}</div>
            </div>
            <div class="address-box">
              <div class="addr-title">🏛️ Institutional Home Branch</div>
              <div class="addr-text">{{ p.branchName || 'Main Campus Branch' }} &bull; {{ p.institutionName || 'Central Metropolitan University' }}</div>
            </div>
          </div>

          <!-- Registered Library Cards -->
          <div class="surface-card">
            <div class="card-top-row">
              <h4>💳 Registered Library Cards</h4>
              <a routerLink="/member/membership" class="btn-soft-green">View Plan &rarr;</a>
            </div>
            <div class="cards-table-wrap" *ngIf="p.cards && p.cards.length > 0; else noCards">
              <table class="cards-table">
                <thead>
                  <tr>
                    <th>Card / Barcode</th>
                    <th>Type</th>
                    <th>Issued</th>
                    <th>Expires</th>
                    <th>Status</th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let card of p.cards">
                    <td>
                      <div class="card-bc"><strong>{{ card.barcode }}</strong></div>
                      <div class="card-sub">#{{ card.cardNumber }}</div>
                    </td>
                    <td>
                      <span class="type-pill" [class.primary]="card.isPrimary">
                        {{ card.isPrimary ? 'Primary' : 'Secondary' }}
                      </span>
                    </td>
                    <td>{{ card.issueDate | date:'mediumDate' }}</td>
                    <td>{{ card.expiryDate | date:'mediumDate' }}</td>
                    <td>
                      <span class="status-pill" [class.active]="card.status === 'Active'">{{ card.status }}</span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
            <ng-template #noCards>
              <p class="muted-sm">No library cards linked to this profile yet.</p>
            </ng-template>
          </div>

          <!-- Account Security -->
          <div class="surface-card">
            <div class="card-top-row">
              <h4>🛡️ Account Security</h4>
            </div>
            <div class="security-list">
              <a routerLink="/member/security" class="sec-row">
                <span class="sec-left">
                  <span class="sec-ico">🔒</span>
                  <span>Change Password</span>
                </span>
                <span class="sec-arrow">&rsaquo;</span>
              </a>
              <a routerLink="/member/security" class="sec-row">
                <span class="sec-left">
                  <span class="sec-ico">🛡️</span>
                  <span>Password Policy &amp; Strength</span>
                </span>
                <span class="sec-badge">Protected</span>
              </a>
              <a routerLink="/member/notifications" class="sec-row">
                <span class="sec-left">
                  <span class="sec-ico">🔔</span>
                  <span>Alert &amp; Login Preferences</span>
                </span>
                <span class="sec-arrow">&rsaquo;</span>
              </a>
            </div>
          </div>
        </section>
      </div>
    </div>
  `,
  styles: [`
    .profile-page,.profile-content,.kv-list,.security-list,.right-stack,.hero-dates-block,.field-group{display:flex;flex-direction:column}
    .profile-page,.profile-content,.middle-grid,.bottom-trio-grid{gap:1.25rem}
    .loading-wrap{display:flex;justify-content:center;padding:4rem 0}
    .page-header-row,.hero-main,.hero-identity,.member-id-line,.ecard-head,.ecard-foot,.stat-tile,.card-top-row,.kv-row,.sec-row,.sec-left,.edit-actions{display:flex;align-items:center}
    .page-header-row,.ecard-foot,.card-top-row,.kv-row,.sec-row{justify-content:space-between}
    .page-header-row,.hero-main{flex-wrap:wrap;gap:1rem}
    .page-header-row h2{margin:0 0 .25rem;font-size:1.6rem;font-weight:700;color:#0f172a}
    .subtitle,.muted-sm{margin:0;font-size:.88rem;color:#64748b}
    .btn-outline-edit{display:inline-flex;align-items:center;gap:.45rem;padding:.5rem 1rem;border-radius:8px;border:1px solid #cbd5e1;background:#fff;color:#166534;font-weight:600;font-size:.875rem;cursor:pointer}
    .btn-outline-edit:hover,.sec-row:hover{background:#f0fdf4;border-color:#86efac}

    .hero-banner-card,.surface-card,.stat-tile{background:#fff;border:1px solid #e2e8f0;border-radius:12px;box-shadow:0 1px 4px rgba(15,23,42,.04)}
    .hero-banner-card{position:relative;padding:1.5rem 1.75rem;overflow:hidden}
    .hero-bg-art{position:absolute;inset:0 0 0 auto;width:52%;background:linear-gradient(90deg,#fff 0%,rgba(255,255,255,.72) 45%,rgba(255,255,255,.15) 100%),url('/images/auth-library-bg.jpg') center/cover no-repeat;pointer-events:none}
    .hero-main{position:relative;z-index:1;gap:3rem}
    .hero-identity{gap:1.25rem}
    .avatar-wrap{position:relative;width:92px;height:92px;flex-shrink:0}
    .avatar-img{width:100%;height:100%;border-radius:50%;object-fit:cover;border:3px solid #dcfce7;background:#e2e8f0}
    .avatar-cam-btn{position:absolute;right:0;bottom:0;width:28px;height:28px;border-radius:50%;border:2px solid #fff;background:#fff;color:#15803d;display:inline-flex;align-items:center;justify-content:center;cursor:pointer}
    .identity-text h3{margin:0 0 .25rem;font-size:1.45rem;font-weight:700;color:#0f172a}
    .member-id-line{gap:.45rem;font-size:.875rem;color:#475569;margin-bottom:.5rem}
    .copy-btn,.edit-link,.link-muted{border:none;background:none;cursor:pointer}
    .copy-btn{color:#64748b;padding:.15rem;display:inline-flex;border-radius:4px}
    .copy-btn:hover{color:#15803d;background:#f0fdf4}
    .verified-pill,.active-member-pill,.sec-badge,.status-pill.active{background:#dcfce7;color:#15803d;border-radius:9999px;font-weight:600}
    .verified-pill,.active-member-pill{display:inline-flex;align-items:center;gap:.4rem;padding:.22rem .68rem;font-size:.78rem;width:fit-content}
    .hero-dates-block{gap:.45rem;background:rgba(255,255,255,.88);padding:.65rem 1rem;border-radius:10px;border:1px solid #e2e8f0}
    .active-member-pill .dot{width:7px;height:7px;border-radius:50%;background:currentColor}
    .active-member-pill.inactive,.status-pill{background:#fee2e2;color:#b91c1c;border-radius:9999px;font-size:.72rem;font-weight:600;padding:.15rem .55rem}
    .hero-date-row{display:flex;align-items:center;gap:.4rem;font-size:.82rem;color:#475569}

    .edit-panel{border-left:4px solid #16a34a}
    .edit-form-grid{display:grid;grid-template-columns:1fr 2fr;gap:1rem;margin-top:.75rem;align-items:end}
    .field-group{gap:.35rem}
    .field-group label{font-size:.8rem;font-weight:600;color:#334155}
    .form-control{width:100%;padding:.55rem .75rem;border:1px solid #cbd5e1;border-radius:6px;font-size:.875rem;color:#0f172a;font-family:inherit}
    .form-control:focus{outline:none;border-color:#16a34a;box-shadow:0 0 0 3px rgba(22,163,74,.14)}
    .edit-actions{grid-column:1/-1;justify-content:flex-end;gap:.75rem}
    .btn-cancel,.btn-save-green{padding:.55rem 1.2rem;border-radius:6px;font-weight:600;font-size:.85rem;cursor:pointer}
    .btn-cancel{border:1px solid #cbd5e1;background:#fff;color:#475569}
    .btn-save-green{border:none;background:linear-gradient(90deg,#14532d,#16a34a);color:#fff}
    .btn-save-green:disabled{opacity:.6;cursor:not-allowed}

    .middle-grid{display:grid;grid-template-columns:335px 1fr;align-items:stretch}
    .emerald-card{position:relative;background:linear-gradient(140deg,#064e3b,#14532d 55%,#166534);color:#fff;border-radius:14px;padding:1.35rem;display:flex;flex-direction:column;justify-content:space-between;gap:1rem;box-shadow:0 12px 26px rgba(6,78,59,.25);overflow:hidden}
    .card-leaves{position:absolute;top:0;right:0;width:115px;height:95px;pointer-events:none}
    .ecard-head{gap:.65rem}
    .ecard-brand{font-weight:700;font-size:1rem}
    .ecard-sub{font-size:.72rem;color:rgba(255,255,255,.8)}
    .ecard-name{font-size:1.3rem;font-weight:700}
    .ecard-num,.barcode-code{font-family:monospace}
    .ecard-num{font-size:.85rem;color:#bbf7d0;margin-top:.1rem}
    .ecard-barcode-box{background:#fff;color:#0f172a;border-radius:8px;padding:.65rem .75rem .45rem;text-align:center}
    .barcode-bars{display:flex;justify-content:center;height:36px;gap:2px;margin-bottom:.3rem}
    .barcode-bars span{width:2px;background:#0f172a}
    .barcode-bars span.w2{width:4px}
    .barcode-bars span.w3{width:1.5px;margin:0 1px}
    .barcode-code{font-size:.75rem;font-weight:700;letter-spacing:1px}
    .ecard-foot{align-items:flex-end;padding-top:.5rem;border-top:1px solid rgba(255,255,255,.2);gap:.5rem}
    .ecard-lbl{display:block;font-size:.68rem;color:rgba(255,255,255,.72)}
    .ecard-val,.addr-title,.addr-text,.cards-table{font-size:.82rem}
    .ecard-val,.addr-title{font-weight:700}
    .ecard-status{font-size:.72rem;font-weight:700;padding:.18rem .6rem;border-radius:9999px;background:rgba(255,255,255,.2)}
    .ecard-status.active{background:#22c55e;color:#fff}

    .right-stack{gap:1.15rem}
    .stats-trio{display:grid;grid-template-columns:repeat(3,1fr);gap:1rem}
    .stat-tile{padding:1rem 1.25rem;gap:.9rem}
    .stat-icon-box{width:42px;height:42px;border-radius:10px;background:#f0fdf4;border:1px solid #dcfce7;display:flex;align-items:center;justify-content:center;font-size:1.2rem;flex-shrink:0}
    .stat-num{font-size:1.55rem;font-weight:800;color:#0f172a;line-height:1.1}
    .stat-lbl{font-size:.8rem;color:#64748b;margin-top:.15rem}
    .dual-info-grid{display:grid;grid-template-columns:1fr 1fr;gap:1rem;flex:1}

    .surface-card{padding:1.2rem 1.35rem}
    .card-top-row{margin-bottom:.9rem;gap:.5rem}
    .card-top-row h3,.card-top-row h4{margin:0;font-size:1rem;font-weight:700;color:#0f172a}
    .edit-link,.link-muted{font-size:.8rem;font-weight:600;color:#15803d}
    .btn-soft-green{font-size:.78rem;font-weight:600;color:#15803d;background:#f0fdf4;border:1px solid #bbf7d0;padding:.25rem .65rem;border-radius:6px;text-decoration:none}
    .kv-list,.security-list{gap:.55rem}
    .kv-row{gap:.75rem;font-size:.84rem;padding-bottom:.45rem;border-bottom:1px solid #f8fafc}
    .kv-row:last-child{border-bottom:none;padding-bottom:0}
    .kv-key{color:#64748b;flex-shrink:0}
    .kv-val{color:#0f172a;font-weight:600;text-align:right;word-break:break-word}

    .bottom-trio-grid{display:grid;grid-template-columns:1fr 1.45fr 1fr}
    .address-box{padding:.75rem .9rem;border-radius:8px;border:1px solid #e2e8f0;background:#f8fafc;margin-bottom:.65rem}
    .address-box:last-child{margin-bottom:0}
    .address-box.highlight{background:#f0fdf4;border-color:#bbf7d0}
    .addr-title{color:#0f172a;margin-bottom:.25rem}
    .addr-text{color:#475569;line-height:1.45}

    .cards-table-wrap{overflow-x:auto}
    .cards-table{width:100%;border-collapse:collapse}
    .cards-table th{text-align:left;padding:.5rem .6rem;color:#64748b;font-weight:600;border-bottom:1px solid #e2e8f0;background:#f8fafc}
    .cards-table td{padding:.6rem;border-bottom:1px solid #f1f5f9;color:#1e293b}
    .card-sub{font-size:.72rem;color:#64748b}
    .type-pill{font-size:.72rem;font-weight:600;padding:.15rem .5rem;border-radius:4px;background:#f1f5f9;color:#475569}
    .type-pill.primary{background:#eff6ff;color:#2563eb}
    .sec-row{padding:.7rem .85rem;border-radius:8px;border:1px solid #f1f5f9;background:#f8fafc;text-decoration:none;color:#1e293b;font-size:.85rem;font-weight:600}
    .sec-left{gap:.6rem}
    .sec-arrow{font-size:1.2rem;color:#64748b}
    .sec-badge{font-size:.72rem;padding:.15rem .55rem}

    @media(max-width:1120px){.middle-grid,.bottom-trio-grid{grid-template-columns:1fr}}
    @media(max-width:720px){.stats-trio,.dual-info-grid,.edit-form-grid{grid-template-columns:1fr}.hero-bg-art{display:none}}
  `]
})
export class MemberProfileComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(FormBuilder);
  private readonly cdr = inject(ChangeDetectorRef);

  loading = true;
  saving = false;
  editing = false;
  error: string | null = null;
  profile: MemberProfileDto | null = null;

  activeLoansCount = 0;
  booksBorrowedCount = 0;
  avatarUrl = '/images/default-patron-avatar.jpg';

  profileForm: FormGroup = this.fb.group({
    phoneNumber: [''],
    address: ['']
  });

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.loading = true;
    this.error = null;

    forkJoin({
      profile: this.memberPortalService.getProfile(),
      dashboard: this.memberPortalService.getDashboard().pipe(catchError(() => of(null))),
      loanHistory: this.memberPortalService.getLoanHistory(1, 1).pipe(catchError(() => of(null)))
    }).subscribe({
      next: ({ profile, dashboard, loanHistory }) => {
        this.profile = profile;
        this.activeLoansCount = dashboard?.activeLoansCount ?? 0;
        this.booksBorrowedCount = Math.max(
          loanHistory?.totalCount ?? 0,
          this.activeLoansCount
        );

        const savedAvatar = localStorage.getItem(`lms_avatar_${profile.memberId}`);
        this.avatarUrl = savedAvatar || '/images/default-patron-avatar.jpg';

        this.profileForm.patchValue({
          phoneNumber: profile.phoneNumber || '',
          address: profile.address || ''
        });
        this.profileForm.markAsPristine();
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = err.error?.detail || err.error?.message || 'Failed to load profile details.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  formatTwoDigits(val: number): string {
    return val < 10 ? `0${val}` : `${val}`;
  }

  toggleEditMode(): void {
    this.editing = !this.editing;
    if (this.editing && this.profile) {
      this.profileForm.patchValue({
        phoneNumber: this.profile.phoneNumber || '',
        address: this.profile.address || ''
      });
    }
    this.cdr.markForCheck();
  }

  openEditMode(): void {
    this.editing = true;
    if (this.profile) {
      this.profileForm.patchValue({
        phoneNumber: this.profile.phoneNumber || '',
        address: this.profile.address || ''
      });
    }
    this.cdr.markForCheck();
  }

  cancelEdit(): void {
    this.editing = false;
    this.cdr.markForCheck();
  }

  copyMemberId(memberNumber: string): void {
    navigator.clipboard?.writeText(memberNumber).then(() => {
      this.toast.success(`Copied Member ID "${memberNumber}" to clipboard.`, 'Copied');
    }).catch(() => {});
  }

  onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file || !this.profile) return;

    const reader = new FileReader();
    reader.onload = () => {
      if (typeof reader.result === 'string') {
        this.avatarUrl = reader.result;
        localStorage.setItem(`lms_avatar_${this.profile!.memberId}`, reader.result);
        this.toast.success('Profile picture updated for this browser.', 'Photo Updated');
        this.cdr.markForCheck();
      }
    };
    reader.readAsDataURL(file);
  }

  onAvatarError(): void {
    this.avatarUrl = 'data:image/svg+xml;utf8,' + encodeURIComponent(
      `<svg xmlns="http://www.w3.org/2000/svg" width="92" height="92" viewBox="0 0 92 92"><rect width="92" height="92" rx="46" fill="#166534"/><text x="50%" y="54%" dominant-baseline="middle" text-anchor="middle" fill="#ffffff" font-family="sans-serif" font-size="30" font-weight="700">${this.getInitials()}</text></svg>`
    );
  }

  private getInitials(): string {
    const f = this.profile?.firstName?.[0] || 'M';
    const l = this.profile?.lastName?.[0] || '';
    return (f + l).toUpperCase();
  }

  onSubmit(): void {
    if (this.profileForm.invalid || this.saving) return;

    this.saving = true;
    this.cdr.markForCheck();
    const req = {
      phoneNumber: this.profileForm.get('phoneNumber')?.value?.trim() || null,
      address: this.profileForm.get('address')?.value?.trim() || null
    };

    this.memberPortalService.updateProfile(req).subscribe({
      next: (updated) => {
        this.profile = updated;
        this.profileForm.patchValue({
          phoneNumber: updated.phoneNumber || '',
          address: updated.address || ''
        });
        this.profileForm.markAsPristine();
        this.saving = false;
        this.editing = false;
        this.cdr.markForCheck();
        this.toast.success('Your profile details have been successfully updated.', 'Profile Updated');
      },
      error: (err) => {
        const msg = err.error?.detail || err.error?.message || 'Failed to update profile. Please try again.';
        this.toast.error(msg, 'Update Failed');
        this.saving = false;
        this.cdr.markForCheck();
      }
    });
  }
}
