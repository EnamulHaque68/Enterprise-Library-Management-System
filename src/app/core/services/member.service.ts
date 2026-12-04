import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  PagedList,
  Member,
  MemberDetail,
  MemberFilterRequest,
  CreateMemberRequest,
  UpdateMemberRequest,
  ChangeMemberStatusRequest,
  LinkUserAccountRequest,
  MemberEligibility,
  LibraryCard,
  IssueLibraryCardRequest,
  UpdateLibraryCardStatusRequest,
  MembershipType,
  CreateMembershipTypeRequest,
  UpdateMembershipTypeRequest,
  MembershipRenewal,
  RenewMembershipRequest,
  MemberStatusHistory
} from '../models/member.models';

@Injectable({
  providedIn: 'root'
})
export class MemberService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  // --- Members ---
  getMembers(filter?: MemberFilterRequest): Observable<PagedList<Member>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
      if (filter.status) params = params.set('status', filter.status);
      if (filter.memberCategory) params = params.set('memberCategory', filter.memberCategory);
      if (filter.membershipTypeId) params = params.set('membershipTypeId', filter.membershipTypeId);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.institutionId) params = params.set('institutionId', filter.institutionId);
      if (filter.isExpired !== undefined && filter.isExpired !== null) params = params.set('isExpired', filter.isExpired.toString());
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }
    return this.http.get<PagedList<Member>>(`${this.apiUrl}/members`, { params });
  }

  getMemberById(id: string): Observable<MemberDetail> {
    return this.http.get<MemberDetail>(`${this.apiUrl}/members/${id}`);
  }

  getMemberByNumber(membershipNumber: string): Observable<MemberDetail> {
    return this.http.get<MemberDetail>(`${this.apiUrl}/members/by-number/${encodeURIComponent(membershipNumber)}`);
  }

  getMemberByBarcode(barcode: string): Observable<MemberDetail> {
    return this.http.get<MemberDetail>(`${this.apiUrl}/members/by-barcode/${encodeURIComponent(barcode)}`);
  }

  createMember(request: CreateMemberRequest): Observable<Member> {
    return this.http.post<Member>(`${this.apiUrl}/members`, request);
  }

  updateMember(id: string, request: UpdateMemberRequest): Observable<Member> {
    return this.http.put<Member>(`${this.apiUrl}/members/${id}`, request);
  }

  changeStatus(id: string, request: ChangeMemberStatusRequest): Observable<boolean> {
    return this.http.patch<boolean>(`${this.apiUrl}/members/${id}/status`, request);
  }

  linkUserAccount(id: string, request: LinkUserAccountRequest): Observable<boolean> {
    return this.http.post<boolean>(`${this.apiUrl}/members/${id}/link-user`, request);
  }

  unlinkUserAccount(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/members/${id}/unlink-user`);
  }

  validateEligibility(id: string): Observable<MemberEligibility> {
    return this.http.get<MemberEligibility>(`${this.apiUrl}/members/${id}/eligibility`);
  }

  deleteMember(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/members/${id}`);
  }

  getMemberCards(id: string): Observable<LibraryCard[]> {
    return this.http.get<LibraryCard[]>(`${this.apiUrl}/members/${id}/cards`);
  }

  getMemberRenewals(id: string): Observable<MembershipRenewal[]> {
    return this.http.get<MembershipRenewal[]>(`${this.apiUrl}/members/${id}/renewals`);
  }

  getMemberStatusHistory(id: string): Observable<MemberStatusHistory[]> {
    return this.http.get<MemberStatusHistory[]>(`${this.apiUrl}/members/${id}/status-history`);
  }

  renewMembership(id: string, request: RenewMembershipRequest): Observable<MembershipRenewal> {
    return this.http.post<MembershipRenewal>(`${this.apiUrl}/members/${id}/renew`, request);
  }

  // --- Library Cards ---
  issueCard(request: IssueLibraryCardRequest): Observable<LibraryCard> {
    return this.http.post<LibraryCard>(`${this.apiUrl}/library-cards`, request);
  }

  updateCardStatus(cardId: string, request: UpdateLibraryCardStatusRequest): Observable<boolean> {
    return this.http.patch<boolean>(`${this.apiUrl}/library-cards/${cardId}/status`, request);
  }

  getCardByBarcode(barcode: string): Observable<LibraryCard> {
    return this.http.get<LibraryCard>(`${this.apiUrl}/library-cards/by-barcode/${encodeURIComponent(barcode)}`);
  }

  // --- Membership Types ---
  getMembershipTypes(includeInactive = false): Observable<MembershipType[]> {
    const params = new HttpParams().set('includeInactive', includeInactive.toString());
    return this.http.get<MembershipType[]>(`${this.apiUrl}/membership-types`, { params });
  }

  getMembershipTypeById(id: string): Observable<MembershipType> {
    return this.http.get<MembershipType>(`${this.apiUrl}/membership-types/${id}`);
  }

  createMembershipType(request: CreateMembershipTypeRequest): Observable<MembershipType> {
    return this.http.post<MembershipType>(`${this.apiUrl}/membership-types`, request);
  }

  updateMembershipType(id: string, request: UpdateMembershipTypeRequest): Observable<MembershipType> {
    return this.http.put<MembershipType>(`${this.apiUrl}/membership-types/${id}`, request);
  }

  toggleMembershipTypeStatus(id: string): Observable<boolean> {
    return this.http.patch<boolean>(`${this.apiUrl}/membership-types/${id}/toggle-status`, {});
  }
}
