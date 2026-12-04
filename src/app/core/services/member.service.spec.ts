import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { MemberService } from './member.service';
import {
  Member,
  MemberDetail,
  PagedList,
  MemberEligibility,
  LibraryCard,
  MembershipType,
  MembershipRenewal
} from '../models/member.models';

describe('MemberService', () => {
  let service: MemberService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        MemberService
      ]
    });

    service = TestBed.inject(MemberService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get members with filter parameters', () => {
    const mockResponse: PagedList<Member> = {
      items: [
        {
          id: 'mem-1',
          tenantId: 'tenant-1',
          membershipTypeId: 'mt-1',
          membershipTypeName: 'Student',
          membershipTypeCode: 'STUDENT',
          membershipNumber: 'MEM-2026-00001',
          firstName: 'Alice',
          lastName: 'Smith',
          fullName: 'Alice Smith',
          email: 'alice@example.com',
          memberCategory: 'Student',
          status: 'Active',
          membershipStartDate: '2026-01-01T00:00:00Z',
          membershipExpiryDate: '2027-01-01T00:00:00Z',
          totalActiveLoans: 0,
          overdueLoansCount: 0,
          outstandingFineBalance: 0,
          hasPortalAccess: false,
          createdAtUtc: '2026-01-01T00:00:00Z'
        }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getMembers({ searchTerm: 'Alice', status: 'Active' }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].membershipNumber).toBe('MEM-2026-00001');
      expect(res.items[0].fullName).toBe('Alice Smith');
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/members') && r.params.get('searchTerm') === 'Alice');
    expect(req.request.method).toBe('GET');
    req.flush(mockResponse);
  });

  it('should get member by id with detail', () => {
    const mockDetail: MemberDetail = {
      id: 'mem-1',
      tenantId: 'tenant-1',
      membershipTypeId: 'mt-1',
      membershipTypeName: 'Student',
      membershipTypeCode: 'STUDENT',
      membershipNumber: 'MEM-2026-00001',
      firstName: 'Alice',
      lastName: 'Smith',
      fullName: 'Alice Smith',
      email: 'alice@example.com',
      memberCategory: 'Student',
      status: 'Active',
      membershipStartDate: '2026-01-01T00:00:00Z',
      membershipExpiryDate: '2027-01-01T00:00:00Z',
      totalActiveLoans: 0,
      overdueLoansCount: 0,
      outstandingFineBalance: 0,
      hasPortalAccess: true,
      userEmail: 'alice@example.com',
      createdAtUtc: '2026-01-01T00:00:00Z',
      libraryCards: [],
      statusHistories: [],
      renewals: []
    };

    service.getMemberById('mem-1').subscribe(res => {
      expect(res.id).toBe('mem-1');
      expect(res.hasPortalAccess).toBe(true);
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/members/mem-1'));
    expect(req.request.method).toBe('GET');
    req.flush(mockDetail);
  });

  it('should create new member', () => {
    const createReq = {
      membershipTypeId: 'mt-1',
      firstName: 'Bob',
      lastName: 'Jones',
      email: 'bob@example.com',
      memberCategory: 'Faculty'
    };

    const mockCreated: Member = {
      id: 'mem-2',
      tenantId: 'tenant-1',
      membershipTypeId: 'mt-1',
      membershipTypeName: 'Faculty & Staff',
      membershipTypeCode: 'FACULTY',
      membershipNumber: 'MEM-2026-00002',
      firstName: 'Bob',
      lastName: 'Jones',
      fullName: 'Bob Jones',
      email: 'bob@example.com',
      memberCategory: 'Faculty',
      status: 'Active',
      membershipStartDate: '2026-11-27T00:00:00Z',
      membershipExpiryDate: '2027-11-27T00:00:00Z',
      totalActiveLoans: 0,
      overdueLoansCount: 0,
      outstandingFineBalance: 0,
      hasPortalAccess: false,
      createdAtUtc: '2026-11-27T00:00:00Z'
    };

    service.createMember(createReq).subscribe(res => {
      expect(res.id).toBe('mem-2');
      expect(res.membershipNumber).toBe('MEM-2026-00002');
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/members'));
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(createReq);
    req.flush(mockCreated);
  });

  it('should validate member eligibility', () => {
    const mockEligibility: MemberEligibility = {
      memberId: 'mem-1',
      membershipNumber: 'MEM-2026-00001',
      fullName: 'Alice Smith',
      status: 'Active',
      isEligible: true,
      maxAllowedLoans: 10,
      currentActiveLoans: 2,
      overdueLoansCount: 0,
      outstandingFineBalance: 0,
      maxFineThreshold: 15,
      membershipExpiryDate: '2027-01-01T00:00:00Z',
      isExpired: false,
      ineligibilityReasons: []
    };

    service.validateEligibility('mem-1').subscribe(res => {
      expect(res.isEligible).toBe(true);
      expect(res.maxAllowedLoans).toBe(10);
      expect(res.ineligibilityReasons.length).toBe(0);
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/members/mem-1/eligibility'));
    expect(req.request.method).toBe('GET');
    req.flush(mockEligibility);
  });

  it('should change member status', () => {
    service.changeStatus('mem-1', { newStatus: 'Suspended', reason: 'Unpaid loss fee' }).subscribe(res => {
      expect(res).toBe(true);
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/members/mem-1/status'));
    expect(req.request.method).toBe('PATCH');
    req.flush(true);
  });

  it('should issue a library card', () => {
    const issueReq = {
      memberId: 'mem-1',
      isPrimary: true
    };

    const mockCard: LibraryCard = {
      id: 'card-1',
      tenantId: 'tenant-1',
      memberId: 'mem-1',
      memberName: 'Alice Smith',
      cardNumber: 'CARD-2026000001',
      barcode: 'CARD-2026000001',
      issueDate: '2026-11-27T00:00:00Z',
      expiryDate: '2027-11-27T00:00:00Z',
      status: 'Active',
      isPrimary: true,
      createdAtUtc: '2026-11-27T00:00:00Z'
    };

    service.issueCard(issueReq).subscribe(res => {
      expect(res.barcode).toBe('CARD-2026000001');
      expect(res.isPrimary).toBe(true);
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/library-cards'));
    expect(req.request.method).toBe('POST');
    req.flush(mockCard);
  });

  it('should get membership types', () => {
    const mockTypes: MembershipType[] = [
      {
        id: 'mt-1',
        tenantId: 'tenant-1',
        name: 'Standard Patron',
        code: 'STANDARD',
        durationMonths: 12,
        membershipFee: 0,
        maxSimultaneousLoans: 5,
        loanPeriodDays: 14,
        gracePeriodDays: 2,
        maxRenewalCount: 2,
        dailyFineAmount: 0.5,
        maxFineThreshold: 20,
        requiresApproval: false,
        isActive: true,
        activeMemberCount: 15,
        createdAtUtc: '2026-01-01T00:00:00Z'
      }
    ];

    service.getMembershipTypes().subscribe(res => {
      expect(res.length).toBe(1);
      expect(res[0].code).toBe('STANDARD');
      expect(res[0].activeMemberCount).toBe(15);
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/membership-types') && r.params.get('includeInactive') === 'false');
    expect(req.request.method).toBe('GET');
    req.flush(mockTypes);
  });

  it('should renew membership', () => {
    const mockRenewal: MembershipRenewal = {
      id: 'ren-1',
      tenantId: 'tenant-1',
      memberId: 'mem-1',
      memberName: 'Alice Smith',
      membershipTypeId: 'mt-1',
      membershipTypeName: 'Student',
      previousExpiryDate: '2026-11-27T00:00:00Z',
      newExpiryDate: '2027-11-27T00:00:00Z',
      renewalDate: '2026-11-27T00:00:00Z',
      feePaid: 15,
      processedBy: 'admin',
      createdAtUtc: '2026-11-27T00:00:00Z'
    };

    service.renewMembership('mem-1', { feePaid: 15 }).subscribe(res => {
      expect(res.feePaid).toBe(15);
      expect(res.newExpiryDate).toBe('2027-11-27T00:00:00Z');
    });

    const req = httpMock.expectOne(r => r.url.endsWith('/members/mem-1/renew'));
    expect(req.request.method).toBe('POST');
    req.flush(mockRenewal);
  });
});
