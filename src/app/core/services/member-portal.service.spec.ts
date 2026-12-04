import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { MemberPortalService } from './member-portal.service';
import { environment } from '../../../environments/environment';
import {
  MemberDashboardDto,
  MemberProfileDto,
  MemberMembershipInfoDto,
  UpdateMyProfileRequest,
  CreateMyReservationRequest,
  ChangePasswordRequest,
  PaymentReceiptDto
} from '../models/member-portal.models';

describe('MemberPortalService', () => {
  let service: MemberPortalService;
  let httpMock: HttpTestingController;
  const baseUrl = `${environment.apiUrl}/member-portal`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        MemberPortalService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(MemberPortalService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('getDashboard should perform GET to /member-portal/dashboard', () => {
    const mockDashboard: Partial<MemberDashboardDto> = {
      memberId: 'm-1',
      fullName: 'Jane Doe',
      membershipNumber: 'MEM-001',
      activeLoansCount: 2,
      outstandingFineBalance: 0
    };

    service.getDashboard().subscribe(res => {
      expect(res.fullName).toBe('Jane Doe');
      expect(res.activeLoansCount).toBe(2);
    });

    const req = httpMock.expectOne(`${baseUrl}/dashboard`);
    expect(req.request.method).toBe('GET');
    req.flush(mockDashboard);
  });

  it('getProfile should perform GET to /member-portal/profile', () => {
    const mockProfile: Partial<MemberProfileDto> = {
      memberId: 'm-1',
      fullName: 'Jane Doe',
      email: 'jane@test.org',
      cards: []
    };

    service.getProfile().subscribe(res => {
      expect(res.fullName).toBe('Jane Doe');
      expect(res.email).toBe('jane@test.org');
    });

    const req = httpMock.expectOne(`${baseUrl}/profile`);
    expect(req.request.method).toBe('GET');
    req.flush(mockProfile);
  });

  it('updateProfile should perform PUT to /member-portal/profile', () => {
    const updateReq: UpdateMyProfileRequest = {
      phoneNumber: '+1 555-1234',
      address: '742 Evergreen Terrace'
    };

    service.updateProfile(updateReq).subscribe(res => {
      expect(res.phoneNumber).toBe('+1 555-1234');
    });

    const req = httpMock.expectOne(`${baseUrl}/profile`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(updateReq);
    req.flush({ memberId: 'm-1', phoneNumber: '+1 555-1234' });
  });

  it('getMembershipInfo should perform GET to /member-portal/membership', () => {
    const mockMembership: Partial<MemberMembershipInfoDto> = {
      membershipNumber: 'MEM-001',
      membershipTypeName: 'Student',
      maxAllowedLoans: 5,
      loanPeriodDays: 14
    };

    service.getMembershipInfo().subscribe(res => {
      expect(res.membershipTypeName).toBe('Student');
      expect(res.maxAllowedLoans).toBe(5);
    });

    const req = httpMock.expectOne(`${baseUrl}/membership`);
    expect(req.request.method).toBe('GET');
    req.flush(mockMembership);
  });

  it('getActiveLoans should perform GET to /member-portal/loans/active', () => {
    service.getActiveLoans().subscribe(res => {
      expect(res.length).toBe(1);
    });

    const req = httpMock.expectOne(`${baseUrl}/loans/active`);
    expect(req.request.method).toBe('GET');
    req.flush([{ id: 'l-1', bookTitle: 'Clean Architecture' }]);
  });

  it('renewLoan should perform POST to /member-portal/loans/{id}/renew', () => {
    service.renewLoan('loan-123', 'Need extra time').subscribe(res => {
      expect(res.id).toBe('loan-123');
    });

    const req = httpMock.expectOne(`${baseUrl}/loans/loan-123/renew`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ notes: 'Need extra time' });
    req.flush({ id: 'loan-123', renewalCount: 1 });
  });

  it('getActiveReservations should perform GET to /member-portal/reservations/active', () => {
    service.getActiveReservations().subscribe(res => {
      expect(res.length).toBe(1);
    });

    const req = httpMock.expectOne(`${baseUrl}/reservations/active`);
    expect(req.request.method).toBe('GET');
    req.flush([{ id: 'r-1', bookTitle: 'Refactoring' }]);
  });

  it('cancelReservation should perform POST to /member-portal/reservations/{id}/cancel', () => {
    service.cancelReservation('res-123', 'Not needed').subscribe(res => {
      expect(res).toBe(true);
    });

    const req = httpMock.expectOne(`${baseUrl}/reservations/res-123/cancel`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ reason: 'Not needed' });
    req.flush(true);
  });

  it('getOutstandingFines should perform GET to /member-portal/fines/outstanding', () => {
    service.getOutstandingFines().subscribe(res => {
      expect(res.length).toBe(1);
    });

    const req = httpMock.expectOne(`${baseUrl}/fines/outstanding`);
    expect(req.request.method).toBe('GET');
    req.flush([{ id: 'f-1', amount: 5.0, remainingAmount: 5.0 }]);
  });

  it('getPaymentReceipt should perform GET to /member-portal/payments/{id}/receipt', () => {
    const mockReceipt: Partial<PaymentReceiptDto> = {
      receiptNumber: 'RCP-001',
      amount: 10.0,
      paymentMethod: 'Cash'
    };

    service.getPaymentReceipt('pay-1').subscribe(res => {
      expect(res.receiptNumber).toBe('RCP-001');
      expect(res.amount).toBe(10.0);
    });

    const req = httpMock.expectOne(`${baseUrl}/payments/pay-1/receipt`);
    expect(req.request.method).toBe('GET');
    req.flush(mockReceipt);
  });

  it('changePassword should perform POST to /member-portal/security/change-password', () => {
    const pwReq: ChangePasswordRequest = {
      currentPassword: 'old',
      newPassword: 'new',
      confirmNewPassword: 'new'
    };

    service.changePassword(pwReq).subscribe(res => {
      expect(res).toBe(true);
    });

    const req = httpMock.expectOne(`${baseUrl}/security/change-password`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(pwReq);
    req.flush(true);
  });
});
