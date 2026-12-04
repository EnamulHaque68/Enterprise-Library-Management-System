import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { provideZonelessChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { of, delay } from 'rxjs';
import { MemberHomeComponent } from './member-home.component';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { ToastService } from '../../core/services/toast.service';
import { MemberDashboardDto } from '../../core/models/member-portal.models';

describe('MemberHomeComponent (zoneless)', () => {
  const mockDashboard: MemberDashboardDto = {
    memberId: '40000000-0000-0000-0000-000000000005',
    userId: '30000000-0000-0000-0000-000000000005',
    fullName: 'Tanvir Ahmed',
    email: 'admin@bengaltex.com',
    membershipNumber: 'MEM-BD-1001',
    membershipTypeName: 'Faculty & Staff',
    branchName: 'Main Campus Branch',
    membershipStatus: 'Active',
    membershipExpiryDate: new Date(Date.now() + 90 * 86400000).toISOString(),
    daysUntilExpiry: 90,
    isMembershipExpired: false,
    activeLoansCount: 1,
    overdueLoansCount: 0,
    activeReservationsCount: 0,
    readyForPickupReservationsCount: 0,
    outstandingFineBalance: 0,
    unreadNotificationsCount: 0,
    recentLoans: [],
    activeReservations: []
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MemberHomeComponent],
      providers: [
        provideZonelessChangeDetection(),
        provideRouter([]),
        {
          provide: MemberPortalService,
          useValue: {
            getDashboard: () => of(mockDashboard).pipe(delay(10))
          }
        },
        {
          provide: ToastService,
          useValue: { success: () => {}, error: () => {} }
        }
      ]
    }).compileComponents();
  });

  it('should clear loading spinner and render member dashboard after async emission in zoneless mode', async () => {
    const fixture = TestBed.createComponent(MemberHomeComponent);
    fixture.detectChanges();

    expect(fixture.componentInstance.loading).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Loading...');

    await new Promise((resolve) => setTimeout(resolve, 40));
    await fixture.whenStable();

    expect(fixture.componentInstance.loading).toBe(false);
    expect(fixture.nativeElement.textContent).toContain('Welcome back, Tanvir Ahmed!');
    expect(fixture.nativeElement.textContent).toContain('MEM-BD-1001');
  });
});
