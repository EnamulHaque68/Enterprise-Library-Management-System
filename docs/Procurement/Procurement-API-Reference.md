# Procurement API Reference

## 1. Overview
All endpoints are rooted at `/api/v1/procurement` and require Bearer JWT authentication and tenant context.

---

## 2. Endpoints Summary

### Suppliers & Vendors
- `GET /api/v1/procurement/vendors`
  - Permission: `Procurement.View`
  - Query params: `search`, `isActive`, `pageNumber`, `pageSize`
  - Response: `PagedList<VendorDto>`
- `GET /api/v1/procurement/vendors/{id}`
  - Permission: `Procurement.View`
  - Response: `VendorDto`
- `POST /api/v1/procurement/vendors`
  - Permission: `Procurement.Manage`
  - Body: `CreateVendorRequest`
  - Response: `201 Created` (`VendorDto`)
- `PUT /api/v1/procurement/vendors/{id}`
  - Permission: `Procurement.Manage`
  - Body: `UpdateVendorRequest`
  - Response: `200 OK` (`VendorDto`)
- `DELETE /api/v1/procurement/vendors/{id}`
  - Permission: `Procurement.Manage`
  - Response: `204 NoContent` (deactivates vendor)

### Acquisition Requests
- `GET /api/v1/procurement/requests`
  - Permission: `Procurement.View`
  - Query params: `branchId`, `status`, `search`, `pageNumber`, `pageSize`
  - Response: `PagedList<PurchaseRequestDto>`
- `GET /api/v1/procurement/requests/{id}`
  - Permission: `Procurement.View`
  - Response: `PurchaseRequestDto`
- `POST /api/v1/procurement/requests`
  - Permission: `Procurement.Request`
  - Body: `CreatePurchaseRequestRequest`
  - Response: `201 Created` (`PurchaseRequestDto`)
- `PUT /api/v1/procurement/requests/{id}`
  - Permission: `Procurement.Request`
  - Body: `UpdatePurchaseRequestRequest`
  - Response: `200 OK` (`PurchaseRequestDto`)
- `POST /api/v1/procurement/requests/{id}/review`
  - Permission: `Procurement.Approve`
  - Body: `ReviewPurchaseRequestRequest` (`approved: bool`, `notes: string`)
  - Response: `200 OK` (`PurchaseRequestDto`)

### Purchase Orders
- `GET /api/v1/procurement/orders`
  - Permission: `Procurement.View`
  - Query params: `vendorId`, `branchId`, `status`, `search`, `pageNumber`, `pageSize`
  - Response: `PagedList<PurchaseOrderDto>`
- `GET /api/v1/procurement/orders/{id}`
  - Permission: `Procurement.View`
  - Response: `PurchaseOrderDto`
- `POST /api/v1/procurement/orders`
  - Permission: `Procurement.Order`
  - Body: `CreatePurchaseOrderRequest`
  - Response: `201 Created` (`PurchaseOrderDto`)
- `PUT /api/v1/procurement/orders/{id}`
  - Permission: `Procurement.Order`
  - Body: `UpdatePurchaseOrderRequest`
  - Response: `200 OK` (`PurchaseOrderDto`)
- `POST /api/v1/procurement/orders/{id}/submit`
  - Permission: `Procurement.Order`
  - Response: `200 OK` (`PurchaseOrderDto`)
- `POST /api/v1/procurement/orders/{id}/approve`
  - Permission: `Procurement.Approve`
  - Response: `200 OK` (`PurchaseOrderDto`)
- `POST /api/v1/procurement/orders/{id}/issue`
  - Permission: `Procurement.Order`
  - Response: `200 OK` (`PurchaseOrderDto`)
- `POST /api/v1/procurement/orders/{id}/cancel`
  - Permission: `Procurement.Order`
  - Body: `reason: string`
  - Response: `200 OK` (`PurchaseOrderDto`)

### Goods Receiving
- `POST /api/v1/procurement/orders/{id}/receive`
  - Permission: `Procurement.Receive`
  - Body: `ReceivePurchaseOrderRequest`
  - Response: `201 Created` (`GoodsReceiptDto`)
- `GET /api/v1/procurement/receipts`
  - Permission: `Procurement.View`
  - Query params: `purchaseOrderId`, `search`, `pageNumber`, `pageSize`
  - Response: `PagedList<GoodsReceiptDto>`
- `GET /api/v1/procurement/receipts/{id}`
  - Permission: `Procurement.View`
  - Response: `GoodsReceiptDto`

### Dashboard
- `GET /api/v1/procurement/dashboard`
  - Permission: `Procurement.View`
  - Response: `ProcurementDashboardDto`
