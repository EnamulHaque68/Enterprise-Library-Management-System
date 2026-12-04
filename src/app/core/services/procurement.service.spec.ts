import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { ProcurementService } from './procurement.service';
import {
  VendorDto,
  CreateVendorRequest,
  PurchaseRequestDto,
  CreatePurchaseRequestRequest,
  PurchaseOrderDto,
  CreatePurchaseOrderRequest,
  GoodsReceiptDto,
  ReceivePurchaseOrderRequest,
  ProcurementDashboardDto,
  PagedList
} from '../models/procurement.models';

describe('ProcurementService', () => {
  let service: ProcurementService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ProcurementService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProcurementService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get vendors with pagination parameters', () => {
    const mockPaged: PagedList<VendorDto> = {
      items: [
        {
          id: 'v-1',
          name: 'Oxford Press',
          code: 'OXP',
          isActive: true,
          purchaseOrderCount: 3
        }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getVendors({ search: 'Oxford', pageNumber: 1, pageSize: 20 }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].name).toBe('Oxford Press');
    });

    const req = httpTesting.expectOne('/api/v1/procurement/vendors?pageNumber=1&pageSize=20&search=Oxford');
    expect(req.request.method).toBe('GET');
    req.flush(mockPaged);
  });

  it('should create vendor via POST', () => {
    const createReq: CreateVendorRequest = {
      name: 'Cambridge Books',
      code: 'CAM',
      contactPerson: 'Jane Doe',
      email: 'jane@cambridge.org'
    };

    const mockResponse: VendorDto = {
      id: 'v-2',
      name: 'Cambridge Books',
      code: 'CAM',
      contactPerson: 'Jane Doe',
      email: 'jane@cambridge.org',
      isActive: true,
      purchaseOrderCount: 0
    };

    service.createVendor(createReq).subscribe(res => {
      expect(res.id).toBe('v-2');
      expect(res.code).toBe('CAM');
    });

    const req = httpTesting.expectOne('/api/v1/procurement/vendors');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(createReq);
    req.flush(mockResponse);
  });

  it('should create purchase request via POST', () => {
    const createReq: CreatePurchaseRequestRequest = {
      branchId: 'b-1',
      title: 'Design Patterns',
      author: 'GoF',
      quantity: 5,
      estimatedCost: 250
    };

    const mockResponse: PurchaseRequestDto = {
      id: 'pr-1',
      branchId: 'b-1',
      title: 'Design Patterns',
      author: 'GoF',
      quantity: 5,
      estimatedCost: 250,
      status: 'Pending',
      requestDateUtc: new Date().toISOString()
    };

    service.createPurchaseRequest(createReq).subscribe(res => {
      expect(res.status).toBe('Pending');
      expect(res.quantity).toBe(5);
    });

    const req = httpTesting.expectOne('/api/v1/procurement/requests');
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse);
  });

  it('should approve purchase order via POST', () => {
    const mockOrder: PurchaseOrderDto = {
      id: 'po-1',
      vendorId: 'v-1',
      vendorName: 'Oxford Press',
      branchId: 'b-1',
      orderNumber: 'PO-20261127-001',
      orderDateUtc: new Date().toISOString(),
      status: 'Approved',
      totalAmount: 500,
      totalOrderedCount: 10,
      totalReceivedCount: 0,
      items: []
    };

    service.approvePurchaseOrder('po-1').subscribe(res => {
      expect(res.status).toBe('Approved');
    });

    const req = httpTesting.expectOne('/api/v1/procurement/orders/po-1/approve');
    expect(req.request.method).toBe('POST');
    req.flush(mockOrder);
  });

  it('should receive purchase order shipment via POST', () => {
    const receiveReq: ReceivePurchaseOrderRequest = {
      invoiceNumber: 'INV-999',
      invoiceAmount: 250,
      items: [
        {
          purchaseOrderItemId: 'poi-1',
          quantityReceived: 5,
          quantityRejected: 0,
          unitCost: 50
        }
      ]
    };

    const mockReceipt: GoodsReceiptDto = {
      id: 'gr-1',
      purchaseOrderId: 'po-1',
      orderNumber: 'PO-20261127-001',
      vendorName: 'Oxford Press',
      receiptNumber: 'GR-20261127-001',
      receiptDateUtc: new Date().toISOString(),
      invoiceNumber: 'INV-999',
      invoiceAmount: 250,
      items: [
        {
          id: 'gri-1',
          goodsReceiptId: 'gr-1',
          purchaseOrderItemId: 'poi-1',
          itemTitle: 'Design Patterns',
          receivedQuantity: 5,
          rejectedQuantity: 0,
          unitCost: 50,
          lineCost: 250
        }
      ]
    };

    service.receivePurchaseOrder('po-1', receiveReq).subscribe(res => {
      expect(res.receiptNumber).toBe('GR-20261127-001');
      expect(res.items.length).toBe(1);
      expect(res.items[0].receivedQuantity).toBe(5);
    });

    const req = httpTesting.expectOne('/api/v1/procurement/orders/po-1/receive');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(receiveReq);
    req.flush(mockReceipt);
  });

  it('should get dashboard summary via GET', () => {
    const mockDashboard: ProcurementDashboardDto = {
      activeVendorsCount: 12,
      pendingRequestsCount: 4,
      openOrdersCount: 7,
      completedOrdersCount: 45,
      totalSpentThisMonth: 12500,
      totalSpentAllTime: 180000,
      recentOrders: [],
      recentReceipts: []
    };

    service.getDashboard().subscribe(res => {
      expect(res.activeVendorsCount).toBe(12);
      expect(res.openOrdersCount).toBe(7);
      expect(res.totalSpentThisMonth).toBe(12500);
    });

    const req = httpTesting.expectOne('/api/v1/procurement/dashboard');
    expect(req.request.method).toBe('GET');
    req.flush(mockDashboard);
  });
});
