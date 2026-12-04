import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  VendorDto,
  CreateVendorRequest,
  UpdateVendorRequest,
  VendorFilterRequest,
  PurchaseRequestDto,
  CreatePurchaseRequestRequest,
  UpdatePurchaseRequestRequest,
  ReviewPurchaseRequestRequest,
  PurchaseRequestFilterRequest,
  PurchaseOrderDto,
  CreatePurchaseOrderRequest,
  UpdatePurchaseOrderRequest,
  PurchaseOrderFilterRequest,
  GoodsReceiptDto,
  ReceivePurchaseOrderRequest,
  GoodsReceiptFilterRequest,
  ProcurementDashboardDto,
  PagedList
} from '../models/procurement.models';

@Injectable({
  providedIn: 'root'
})
export class ProcurementService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/procurement';

  // Vendors
  getVendors(filter: VendorFilterRequest = {}): Observable<PagedList<VendorDto>> {
    let params = new HttpParams()
      .set('pageNumber', (filter.pageNumber || 1).toString())
      .set('pageSize', (filter.pageSize || 20).toString());

    if (filter.search) params = params.set('search', filter.search);
    if (filter.isActive !== undefined && filter.isActive !== null) {
      params = params.set('isActive', filter.isActive.toString());
    }

    return this.http.get<PagedList<VendorDto>>(`${this.baseUrl}/vendors`, { params });
  }

  getVendorById(id: string): Observable<VendorDto> {
    return this.http.get<VendorDto>(`${this.baseUrl}/vendors/${id}`);
  }

  createVendor(request: CreateVendorRequest): Observable<VendorDto> {
    return this.http.post<VendorDto>(`${this.baseUrl}/vendors`, request);
  }

  updateVendor(id: string, request: UpdateVendorRequest): Observable<VendorDto> {
    return this.http.put<VendorDto>(`${this.baseUrl}/vendors/${id}`, request);
  }

  deactivateVendor(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/vendors/${id}`);
  }

  // Acquisition / Purchase Requests
  getPurchaseRequests(filter: PurchaseRequestFilterRequest = {}): Observable<PagedList<PurchaseRequestDto>> {
    let params = new HttpParams()
      .set('pageNumber', (filter.pageNumber || 1).toString())
      .set('pageSize', (filter.pageSize || 20).toString());

    if (filter.branchId) params = params.set('branchId', filter.branchId);
    if (filter.status) params = params.set('status', filter.status);
    if (filter.search) params = params.set('search', filter.search);

    return this.http.get<PagedList<PurchaseRequestDto>>(`${this.baseUrl}/requests`, { params });
  }

  getPurchaseRequestById(id: string): Observable<PurchaseRequestDto> {
    return this.http.get<PurchaseRequestDto>(`${this.baseUrl}/requests/${id}`);
  }

  createPurchaseRequest(request: CreatePurchaseRequestRequest): Observable<PurchaseRequestDto> {
    return this.http.post<PurchaseRequestDto>(`${this.baseUrl}/requests`, request);
  }

  updatePurchaseRequest(id: string, request: UpdatePurchaseRequestRequest): Observable<PurchaseRequestDto> {
    return this.http.put<PurchaseRequestDto>(`${this.baseUrl}/requests/${id}`, request);
  }

  reviewPurchaseRequest(id: string, request: ReviewPurchaseRequestRequest): Observable<PurchaseRequestDto> {
    return this.http.post<PurchaseRequestDto>(`${this.baseUrl}/requests/${id}/review`, request);
  }

  // Purchase Orders
  getPurchaseOrders(filter: PurchaseOrderFilterRequest = {}): Observable<PagedList<PurchaseOrderDto>> {
    let params = new HttpParams()
      .set('pageNumber', (filter.pageNumber || 1).toString())
      .set('pageSize', (filter.pageSize || 20).toString());

    if (filter.vendorId) params = params.set('vendorId', filter.vendorId);
    if (filter.branchId) params = params.set('branchId', filter.branchId);
    if (filter.status) params = params.set('status', filter.status);
    if (filter.search) params = params.set('search', filter.search);

    return this.http.get<PagedList<PurchaseOrderDto>>(`${this.baseUrl}/orders`, { params });
  }

  getPurchaseOrderById(id: string): Observable<PurchaseOrderDto> {
    return this.http.get<PurchaseOrderDto>(`${this.baseUrl}/orders/${id}`);
  }

  createPurchaseOrder(request: CreatePurchaseOrderRequest): Observable<PurchaseOrderDto> {
    return this.http.post<PurchaseOrderDto>(`${this.baseUrl}/orders`, request);
  }

  updatePurchaseOrder(id: string, request: UpdatePurchaseOrderRequest): Observable<PurchaseOrderDto> {
    return this.http.put<PurchaseOrderDto>(`${this.baseUrl}/orders/${id}`, request);
  }

  submitPurchaseOrder(id: string): Observable<PurchaseOrderDto> {
    return this.http.post<PurchaseOrderDto>(`${this.baseUrl}/orders/${id}/submit`, {});
  }

  approvePurchaseOrder(id: string): Observable<PurchaseOrderDto> {
    return this.http.post<PurchaseOrderDto>(`${this.baseUrl}/orders/${id}/approve`, {});
  }

  issuePurchaseOrder(id: string): Observable<PurchaseOrderDto> {
    return this.http.post<PurchaseOrderDto>(`${this.baseUrl}/orders/${id}/issue`, {});
  }

  cancelPurchaseOrder(id: string, reason?: string): Observable<PurchaseOrderDto> {
    return this.http.post<PurchaseOrderDto>(`${this.baseUrl}/orders/${id}/cancel`, reason ? `"${reason}"` : null);
  }

  // Goods Receiving
  receivePurchaseOrder(id: string, request: ReceivePurchaseOrderRequest): Observable<GoodsReceiptDto> {
    return this.http.post<GoodsReceiptDto>(`${this.baseUrl}/orders/${id}/receive`, request);
  }

  getGoodsReceipts(filter: GoodsReceiptFilterRequest = {}): Observable<PagedList<GoodsReceiptDto>> {
    let params = new HttpParams()
      .set('pageNumber', (filter.pageNumber || 1).toString())
      .set('pageSize', (filter.pageSize || 20).toString());

    if (filter.purchaseOrderId) params = params.set('purchaseOrderId', filter.purchaseOrderId);
    if (filter.search) params = params.set('search', filter.search);

    return this.http.get<PagedList<GoodsReceiptDto>>(`${this.baseUrl}/receipts`, { params });
  }

  getGoodsReceiptById(id: string): Observable<GoodsReceiptDto> {
    return this.http.get<GoodsReceiptDto>(`${this.baseUrl}/receipts/${id}`);
  }

  // Dashboard
  getDashboard(): Observable<ProcurementDashboardDto> {
    return this.http.get<ProcurementDashboardDto>(`${this.baseUrl}/dashboard`);
  }
}
