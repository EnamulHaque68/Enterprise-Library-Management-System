export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface VendorDto {
  id: string;
  name: string;
  code: string;
  contactPerson?: string;
  email?: string;
  phone?: string;
  address?: string;
  isActive: boolean;
  taxId?: string;
  website?: string;
  notes?: string;
  purchaseOrderCount: number;
}

export interface CreateVendorRequest {
  name: string;
  code: string;
  contactPerson?: string;
  email?: string;
  phone?: string;
  address?: string;
  taxId?: string;
  website?: string;
  notes?: string;
}

export interface UpdateVendorRequest {
  name: string;
  contactPerson?: string;
  email?: string;
  phone?: string;
  address?: string;
  taxId?: string;
  website?: string;
  notes?: string;
  isActive: boolean;
}

export interface VendorFilterRequest {
  search?: string;
  isActive?: boolean;
  pageNumber?: number;
  pageSize?: number;
}

export interface PurchaseRequestDto {
  id: string;
  branchId: string;
  branchName?: string;
  requestedBy?: string;
  requestDateUtc: string;
  status: string;
  title: string;
  author?: string;
  isbn?: string;
  quantity: number;
  estimatedCost: number;
  justification?: string;
  bookId?: string;
  reviewedBy?: string;
  reviewDateUtc?: string;
  reviewNotes?: string;
  purchaseOrderId?: string;
}

export interface CreatePurchaseRequestRequest {
  branchId: string;
  title: string;
  author?: string;
  isbn?: string;
  quantity: number;
  estimatedCost: number;
  justification?: string;
  bookId?: string;
}

export interface UpdatePurchaseRequestRequest {
  title: string;
  author?: string;
  isbn?: string;
  quantity: number;
  estimatedCost: number;
  justification?: string;
  bookId?: string;
}

export interface ReviewPurchaseRequestRequest {
  approved: boolean;
  notes?: string;
}

export interface PurchaseRequestFilterRequest {
  branchId?: string;
  status?: string;
  search?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface PurchaseOrderItemDto {
  id: string;
  purchaseOrderId: string;
  title: string;
  author?: string;
  isbn?: string;
  quantity: number;
  unitPrice: number;
  receivedQuantity: number;
  lineTotal: number;
  bookId?: string;
  purchaseRequestId?: string;
}

export interface PurchaseOrderDto {
  id: string;
  vendorId: string;
  vendorName: string;
  branchId: string;
  branchName?: string;
  orderNumber: string;
  orderDateUtc: string;
  expectedDeliveryDateUtc?: string;
  status: string;
  totalAmount: number;
  notes?: string;
  createdBy?: string;
  approvedBy?: string;
  approvedDateUtc?: string;
  totalOrderedCount: number;
  totalReceivedCount: number;
  items: PurchaseOrderItemDto[];
}

export interface CreatePurchaseOrderItemRequest {
  title: string;
  author?: string;
  isbn?: string;
  quantity: number;
  unitPrice: number;
  bookId?: string;
  purchaseRequestId?: string;
}

export interface CreatePurchaseOrderRequest {
  vendorId: string;
  branchId: string;
  expectedDeliveryDateUtc?: string;
  notes?: string;
  items: CreatePurchaseOrderItemRequest[];
}

export interface UpdatePurchaseOrderRequest {
  expectedDeliveryDateUtc?: string;
  notes?: string;
  items: CreatePurchaseOrderItemRequest[];
}

export interface PurchaseOrderFilterRequest {
  vendorId?: string;
  branchId?: string;
  status?: string;
  search?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface GoodsReceiptItemDto {
  id: string;
  goodsReceiptId: string;
  purchaseOrderItemId: string;
  itemTitle: string;
  itemIsbn?: string;
  receivedQuantity: number;
  rejectedQuantity: number;
  rejectionReason?: string;
  unitCost: number;
  lineCost: number;
}

export interface GoodsReceiptDto {
  id: string;
  purchaseOrderId: string;
  orderNumber: string;
  vendorName: string;
  receiptNumber: string;
  receiptDateUtc: string;
  receivedBy?: string;
  notes?: string;
  invoiceNumber?: string;
  invoiceDateUtc?: string;
  invoiceAmount: number;
  items: GoodsReceiptItemDto[];
}

export interface ReceivePurchaseOrderItemRequest {
  purchaseOrderItemId: string;
  quantityReceived: number;
  quantityRejected?: number;
  rejectionReason?: string;
  unitCost?: number;
  catalogBookId?: string;
  locationId?: string;
}

export interface ReceivePurchaseOrderRequest {
  invoiceNumber?: string;
  invoiceDateUtc?: string;
  invoiceAmount?: number;
  notes?: string;
  items: ReceivePurchaseOrderItemRequest[];
}

export interface GoodsReceiptFilterRequest {
  purchaseOrderId?: string;
  search?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface ProcurementDashboardDto {
  activeVendorsCount: number;
  pendingRequestsCount: number;
  openOrdersCount: number;
  completedOrdersCount: number;
  totalSpentThisMonth: number;
  totalSpentAllTime: number;
  recentOrders: PurchaseOrderDto[];
  recentReceipts: GoodsReceiptDto[];
}
