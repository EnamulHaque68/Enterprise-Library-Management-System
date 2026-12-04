import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ProcurementService } from '../../core/services/procurement.service';
import {
  VendorDto,
  CreateVendorRequest,
  PurchaseRequestDto,
  CreatePurchaseRequestRequest,
  ReviewPurchaseRequestRequest,
  PurchaseOrderDto,
  CreatePurchaseOrderRequest,
  CreatePurchaseOrderItemRequest,
  GoodsReceiptDto,
  ReceivePurchaseOrderRequest,
  ReceivePurchaseOrderItemRequest,
  ProcurementDashboardDto
} from '../../core/models/procurement.models';
import { ToastService } from '../../core/services/toast.service';
import { LmsCurrencyPipe } from '../../shared/pipes/lms-currency.pipe';

@Component({
  selector: 'app-procurement-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, LmsCurrencyPipe],
  template: `
    <div class="procurement-dashboard-container">
      <!-- Header Section -->
      <header class="page-header">
        <div class="header-titles">
          <h1>Procurement & Vendor Management</h1>
          <p class="subtitle">Manage suppliers, purchase requisitions, approval workflows, purchase orders, and goods receiving with automatic accession registration.</p>
        </div>
        <div class="header-actions">
          <button type="button" class="btn btn-secondary" (click)="openVendorModal()">
            <span class="btn-icon">🏢</span> Register Vendor
          </button>
          <button type="button" class="btn btn-secondary" (click)="openRequestModal()">
            <span class="btn-icon">📝</span> New Request
          </button>
          <button type="button" class="btn btn-primary" (click)="openCreatePoModal()">
            <span class="btn-icon">🛒</span> Create Order
          </button>
        </div>
      </header>

      <!-- KPI Metrics Strip -->
      <section class="kpi-grid">
        <div class="kpi-card info">
          <div class="kpi-icon">🏢</div>
          <div class="kpi-content">
            <span class="kpi-label">Active Vendors</span>
            <span class="kpi-value">{{ dashboard()?.activeVendorsCount ?? 0 }}</span>
            <span class="kpi-meta">Qualified publishers & suppliers</span>
          </div>
        </div>

        <div class="kpi-card warning">
          <div class="kpi-icon">📋</div>
          <div class="kpi-content">
            <span class="kpi-label">Pending Requests</span>
            <span class="kpi-value">{{ dashboard()?.pendingRequestsCount ?? 0 }}</span>
            <span class="kpi-meta">Awaiting review & approval</span>
          </div>
        </div>

        <div class="kpi-card accent">
          <div class="kpi-icon">📦</div>
          <div class="kpi-content">
            <span class="kpi-label">Open Purchase Orders</span>
            <span class="kpi-value">{{ dashboard()?.openOrdersCount ?? 0 }}</span>
            <span class="kpi-meta">Awaiting vendor fulfillment</span>
          </div>
        </div>

        <div class="kpi-card success">
          <div class="kpi-icon">💵</div>
          <div class="kpi-content">
            <span class="kpi-label">Month Spend</span>
            <span class="kpi-value">{{ dashboard()?.totalSpentThisMonth | lmsCurrency }}</span>
            <span class="kpi-meta">Total: {{ dashboard()?.totalSpentAllTime | lmsCurrency }}</span>
          </div>
        </div>
      </section>

      <!-- Navigation Tabs -->
      <nav class="nav-tabs">
        <button type="button" class="tab-link" [class.active]="activeTab === 'overview'" (click)="setTab('overview')">
          📊 Overview
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'orders'" (click)="setTab('orders')">
          🛒 Purchase Orders
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'requests'" (click)="setTab('requests')">
          📝 Acquisition Requests
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'vendors'" (click)="setTab('vendors')">
          🏢 Vendors
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'receipts'" (click)="setTab('receipts')">
          📦 Goods Receipts
        </button>
      </nav>

      <!-- TAB 1: OVERVIEW -->
      @if (activeTab === 'overview') {
        <section class="overview-grid">
          <div class="overview-card">
            <div class="card-header">
              <h2>Recent Purchase Orders</h2>
              <button class="btn btn-sm btn-outline" (click)="setTab('orders')">View All Orders</button>
            </div>
            <div class="table-responsive">
              <table class="table">
                <thead>
                  <tr>
                    <th>Order #</th>
                    <th>Vendor</th>
                    <th>Date</th>
                    <th>Status</th>
                    <th>Total</th>
                  </tr>
                </thead>
                <tbody>
                  @for (order of dashboard()?.recentOrders; track order.id) {
                    <tr>
                      <td class="font-mono font-bold">{{ order.orderNumber }}</td>
                      <td>{{ order.vendorName }}</td>
                      <td>{{ order.orderDateUtc | date:'shortDate' }}</td>
                      <td><span class="status-badge" [ngClass]="getStatusClass(order.status)">{{ order.status }}</span></td>
                      <td class="text-right font-bold">{{ order.totalAmount | currency:'USD':'symbol':'1.2-2' }}</td>
                    </tr>
                  } @empty {
                    <tr><td colspan="5" class="text-center py-4 text-muted">No recent purchase orders.</td></tr>
                  }
                </tbody>
              </table>
            </div>
          </div>

          <div class="overview-card">
            <div class="card-header">
              <h2>Recent Goods Receipts</h2>
              <button class="btn btn-sm btn-outline" (click)="setTab('receipts')">View All Receipts</button>
            </div>
            <div class="table-responsive">
              <table class="table">
                <thead>
                  <tr>
                    <th>Receipt #</th>
                    <th>Order #</th>
                    <th>Date</th>
                    <th>Received By</th>
                    <th>Invoice</th>
                  </tr>
                </thead>
                <tbody>
                  @for (receipt of dashboard()?.recentReceipts; track receipt.id) {
                    <tr>
                      <td class="font-mono font-bold">{{ receipt.receiptNumber }}</td>
                      <td>{{ receipt.orderNumber }}</td>
                      <td>{{ receipt.receiptDateUtc | date:'shortDate' }}</td>
                      <td>{{ receipt.receivedBy }}</td>
                      <td class="text-right">{{ receipt.invoiceAmount | currency:'USD':'symbol':'1.2-2' }}</td>
                    </tr>
                  } @empty {
                    <tr><td colspan="5" class="text-center py-4 text-muted">No recent receipts recorded.</td></tr>
                  }
                </tbody>
              </table>
            </div>
          </div>
        </section>
      }

      <!-- TAB 2: PURCHASE ORDERS -->
      @if (activeTab === 'orders') {
        <section class="tab-content">
          <div class="table-toolbar">
            <div class="search-box">
              <input type="text" [(ngModel)]="orderSearch" (keyup.enter)="loadOrders()" placeholder="Search by order #, vendor, or book title..." class="form-control" />
            </div>
            <div class="filter-group">
              <select [(ngModel)]="orderStatusFilter" (change)="loadOrders()" class="form-control">
                <option value="">All Statuses</option>
                <option value="Draft">Draft</option>
                <option value="Submitted">Submitted</option>
                <option value="Approved">Approved</option>
                <option value="Issued">Issued</option>
                <option value="PartiallyReceived">Partially Received</option>
                <option value="Completed">Completed</option>
                <option value="Cancelled">Cancelled</option>
              </select>
              <button class="btn btn-secondary" (click)="loadOrders()">Refresh</button>
              <button class="btn btn-primary" (click)="openCreatePoModal()">+ New PO</button>
            </div>
          </div>

          <div class="table-responsive main-table">
            <table class="table">
              <thead>
                <tr>
                  <th>Order #</th>
                  <th>Vendor</th>
                  <th>Date</th>
                  <th>Items</th>
                  <th>Received / Ordered</th>
                  <th>Total Amount</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                @for (po of orders(); track po.id) {
                  <tr>
                    <td class="font-mono font-bold">{{ po.orderNumber }}</td>
                    <td>{{ po.vendorName }}</td>
                    <td>{{ po.orderDateUtc | date:'mediumDate' }}</td>
                    <td>{{ po.items.length }} line(s)</td>
                    <td>
                      <div class="progress-cell">
                        <span>{{ po.totalReceivedCount }} / {{ po.totalOrderedCount }}</span>
                        <div class="progress-bar">
                          <div class="progress-fill" [style.width.%]="po.totalOrderedCount > 0 ? (po.totalReceivedCount / po.totalOrderedCount * 100) : 0"></div>
                        </div>
                      </div>
                    </td>
                    <td class="text-right font-bold">{{ po.totalAmount | currency:'USD':'symbol':'1.2-2' }}</td>
                    <td><span class="status-badge" [ngClass]="getStatusClass(po.status)">{{ po.status }}</span></td>
                    <td class="action-buttons">
                      @if (po.status === 'Draft') {
                        <button class="btn btn-xs btn-outline" (click)="submitOrder(po.id)">Submit</button>
                      }
                      @if (po.status === 'Submitted' || po.status === 'Draft') {
                        <button class="btn btn-xs btn-success" (click)="approveOrder(po.id)">Approve</button>
                      }
                      @if (po.status === 'Approved') {
                        <button class="btn btn-xs btn-primary" (click)="issueOrder(po.id)">Issue</button>
                      }
                      @if (po.status === 'Issued' || po.status === 'PartiallyReceived') {
                        <button class="btn btn-xs btn-accent" (click)="openReceiveModal(po)">Receive</button>
                      }
                      @if (po.status !== 'Completed' && po.status !== 'Cancelled') {
                        <button class="btn btn-xs btn-danger-outline" (click)="cancelOrder(po.id)">Cancel</button>
                      }
                    </td>
                  </tr>
                } @empty {
                  <tr><td colspan="8" class="text-center py-5 text-muted">No purchase orders found matching criteria.</td></tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }

      <!-- TAB 3: ACQUISITION REQUESTS -->
      @if (activeTab === 'requests') {
        <section class="tab-content">
          <div class="table-toolbar">
            <div class="search-box">
              <input type="text" [(ngModel)]="requestSearch" (keyup.enter)="loadRequests()" placeholder="Search by title, author, or ISBN..." class="form-control" />
            </div>
            <div class="filter-group">
              <select [(ngModel)]="requestStatusFilter" (change)="loadRequests()" class="form-control">
                <option value="">All Statuses</option>
                <option value="Pending">Pending</option>
                <option value="Approved">Approved</option>
                <option value="Rejected">Rejected</option>
                <option value="Ordered">Ordered</option>
              </select>
              <button class="btn btn-secondary" (click)="loadRequests()">Refresh</button>
              <button class="btn btn-primary" (click)="openRequestModal()">+ New Request</button>
            </div>
          </div>

          <div class="table-responsive main-table">
            <table class="table">
              <thead>
                <tr>
                  <th>Title & Bibliographic</th>
                  <th>Requested By</th>
                  <th>Date</th>
                  <th>Quantity</th>
                  <th>Est. Cost</th>
                  <th>Status</th>
                  <th>Reviewer / Notes</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                @for (req of requests(); track req.id) {
                  <tr>
                    <td>
                      <div class="title-cell">
                        <strong>{{ req.title }}</strong>
                        <span class="sub-text">{{ req.author ?? 'Unknown Author' }} | ISBN: {{ req.isbn ?? 'N/A' }}</span>
                      </div>
                    </td>
                    <td>{{ req.requestedBy }}</td>
                    <td>{{ req.requestDateUtc | date:'shortDate' }}</td>
                    <td>{{ req.quantity }}</td>
                    <td>{{ req.estimatedCost | currency:'USD':'symbol':'1.2-2' }}</td>
                    <td><span class="status-badge" [ngClass]="getStatusClass(req.status)">{{ req.status }}</span></td>
                    <td>
                      @if (req.reviewedBy) {
                        <div class="review-meta">
                          <small><strong>{{ req.reviewedBy }}</strong> ({{ req.reviewDateUtc | date:'shortDate' }})</small>
                          <small class="text-muted">{{ req.reviewNotes }}</small>
                        </div>
                      } @else {
                        <span class="text-muted">—</span>
                      }
                    </td>
                    <td class="action-buttons">
                      @if (req.status === 'Pending') {
                        <button class="btn btn-xs btn-success" (click)="reviewRequest(req.id, true)">Approve</button>
                        <button class="btn btn-xs btn-danger-outline" (click)="reviewRequest(req.id, false)">Reject</button>
                      }
                    </td>
                  </tr>
                } @empty {
                  <tr><td colspan="8" class="text-center py-5 text-muted">No acquisition requests found.</td></tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }

      <!-- TAB 4: VENDORS -->
      @if (activeTab === 'vendors') {
        <section class="tab-content">
          <div class="table-toolbar">
            <div class="search-box">
              <input type="text" [(ngModel)]="vendorSearch" (keyup.enter)="loadVendors()" placeholder="Search vendor name, code, contact, email..." class="form-control" />
            </div>
            <div class="filter-group">
              <button class="btn btn-secondary" (click)="loadVendors()">Refresh</button>
              <button class="btn btn-primary" (click)="openVendorModal()">+ Register Vendor</button>
            </div>
          </div>

          <div class="table-responsive main-table">
            <table class="table">
              <thead>
                <tr>
                  <th>Code</th>
                  <th>Vendor Name</th>
                  <th>Contact Person</th>
                  <th>Email & Phone</th>
                  <th>Orders</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                @for (v of vendors(); track v.id) {
                  <tr>
                    <td class="font-mono font-bold">{{ v.code }}</td>
                    <td>
                      <div>
                        <strong>{{ v.name }}</strong>
                        @if (v.website) { <small class="d-block text-muted">{{ v.website }}</small> }
                      </div>
                    </td>
                    <td>{{ v.contactPerson ?? '—' }}</td>
                    <td>
                      <div>
                        <div>{{ v.email ?? '—' }}</div>
                        <small class="text-muted">{{ v.phone ?? '' }}</small>
                      </div>
                    </td>
                    <td>{{ v.purchaseOrderCount }} order(s)</td>
                    <td>
                      <span class="status-badge" [ngClass]="v.isActive ? 'badge-success' : 'badge-danger'">
                        {{ v.isActive ? 'Active' : 'Inactive' }}
                      </span>
                    </td>
                    <td class="action-buttons">
                      @if (v.isActive) {
                        <button class="btn btn-xs btn-danger-outline" (click)="deactivateVendor(v.id)">Deactivate</button>
                      }
                    </td>
                  </tr>
                } @empty {
                  <tr><td colspan="7" class="text-center py-5 text-muted">No vendors found.</td></tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }

      <!-- TAB 5: GOODS RECEIPTS -->
      @if (activeTab === 'receipts') {
        <section class="tab-content">
          <div class="table-toolbar">
            <div class="search-box">
              <input type="text" [(ngModel)]="receiptSearch" (keyup.enter)="loadReceipts()" placeholder="Search by receipt #, PO #, or invoice..." class="form-control" />
            </div>
            <div class="filter-group">
              <button class="btn btn-secondary" (click)="loadReceipts()">Refresh</button>
            </div>
          </div>

          <div class="table-responsive main-table">
            <table class="table">
              <thead>
                <tr>
                  <th>Receipt #</th>
                  <th>PO Reference</th>
                  <th>Vendor</th>
                  <th>Date</th>
                  <th>Received By</th>
                  <th>Invoice Ref</th>
                  <th>Invoice Amount</th>
                  <th>Received Items</th>
                </tr>
              </thead>
              <tbody>
                @for (gr of receipts(); track gr.id) {
                  <tr>
                    <td class="font-mono font-bold">{{ gr.receiptNumber }}</td>
                    <td class="font-mono">{{ gr.orderNumber }}</td>
                    <td>{{ gr.vendorName }}</td>
                    <td>{{ gr.receiptDateUtc | date:'mediumDate' }}</td>
                    <td>{{ gr.receivedBy }}</td>
                    <td>{{ gr.invoiceNumber ?? '—' }}</td>
                    <td class="text-right font-bold">{{ gr.invoiceAmount | currency:'USD':'symbol':'1.2-2' }}</td>
                    <td>
                      <ul class="receipt-item-list">
                        @for (item of gr.items; track item.id) {
                          <li>{{ item.itemTitle }}: <strong>{{ item.receivedQuantity }} copy(ies)</strong></li>
                        }
                      </ul>
                    </td>
                  </tr>
                } @empty {
                  <tr><td colspan="8" class="text-center py-5 text-muted">No goods receipts found.</td></tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }

      <!-- MODAL: REGISTER VENDOR -->
      @if (showVendorModal) {
        <div class="modal-backdrop">
          <div class="modal-dialog">
            <div class="modal-header">
              <h3>Register New Supplier / Vendor</h3>
              <button type="button" class="close-btn" (click)="showVendorModal = false">&times;</button>
            </div>
            <div class="modal-body">
              <div class="form-group">
                <label>Vendor Name *</label>
                <input type="text" [(ngModel)]="vendorForm.name" class="form-control" placeholder="e.g. Oxford University Press" />
              </div>
              <div class="form-row">
                <div class="form-group">
                  <label>Supplier Code *</label>
                  <input type="text" [(ngModel)]="vendorForm.code" class="form-control" placeholder="e.g. OXP-01" />
                </div>
                <div class="form-group">
                  <label>Contact Person</label>
                  <input type="text" [(ngModel)]="vendorForm.contactPerson" class="form-control" placeholder="e.g. Alice Smith" />
                </div>
              </div>
              <div class="form-row">
                <div class="form-group">
                  <label>Email</label>
                  <input type="email" [(ngModel)]="vendorForm.email" class="form-control" placeholder="orders@oxfordpress.com" />
                </div>
                <div class="form-group">
                  <label>Phone</label>
                  <input type="text" [(ngModel)]="vendorForm.phone" class="form-control" placeholder="+1-555-0199" />
                </div>
              </div>
              <div class="form-group">
                <label>Address</label>
                <textarea [(ngModel)]="vendorForm.address" class="form-control" rows="2" placeholder="Full mailing and shipping address..."></textarea>
              </div>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" (click)="showVendorModal = false">Cancel</button>
              <button type="button" class="btn btn-primary" (click)="saveVendor()">Register Vendor</button>
            </div>
          </div>
        </div>
      }

      <!-- MODAL: CREATE ACQUISITION REQUEST -->
      @if (showRequestModal) {
        <div class="modal-backdrop">
          <div class="modal-dialog">
            <div class="modal-header">
              <h3>Create Book Acquisition Request</h3>
              <button type="button" class="close-btn" (click)="showRequestModal = false">&times;</button>
            </div>
            <div class="modal-body">
              <div class="form-group">
                <label>Book Title *</label>
                <input type="text" [(ngModel)]="requestForm.title" class="form-control" placeholder="e.g. Clean Architecture: A Craftsman's Guide" />
              </div>
              <div class="form-row">
                <div class="form-group">
                  <label>Author</label>
                  <input type="text" [(ngModel)]="requestForm.author" class="form-control" placeholder="e.g. Robert C. Martin" />
                </div>
                <div class="form-group">
                  <label>ISBN</label>
                  <input type="text" [(ngModel)]="requestForm.isbn" class="form-control" placeholder="e.g. 9780134494166" />
                </div>
              </div>
              <div class="form-row">
                <div class="form-group">
                  <label>Quantity *</label>
                  <input type="number" [(ngModel)]="requestForm.quantity" min="1" class="form-control" />
                </div>
                <div class="form-group">
                  <label>Estimated Cost (USD)</label>
                  <input type="number" [(ngModel)]="requestForm.estimatedCost" min="0" step="0.01" class="form-control" />
                </div>
              </div>
              <div class="form-group">
                <label>Justification / Need</label>
                <textarea [(ngModel)]="requestForm.justification" class="form-control" rows="2" placeholder="Course reserve, faculty recommendation, high patron demand..."></textarea>
              </div>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" (click)="showRequestModal = false">Cancel</button>
              <button type="button" class="btn btn-primary" (click)="saveRequest()">Submit Request</button>
            </div>
          </div>
        </div>
      }

      <!-- MODAL: CREATE PURCHASE ORDER -->
      @if (showCreatePoModal) {
        <div class="modal-backdrop">
          <div class="modal-dialog modal-lg">
            <div class="modal-header">
              <h3>Create Purchase Order</h3>
              <button type="button" class="close-btn" (click)="showCreatePoModal = false">&times;</button>
            </div>
            <div class="modal-body">
              <div class="form-row">
                <div class="form-group">
                  <label>Select Vendor *</label>
                  <select [(ngModel)]="poForm.vendorId" class="form-control">
                    <option value="">-- Choose Vendor --</option>
                    @for (v of vendors(); track v.id) {
                      <option [value]="v.id">{{ v.name }} ({{ v.code }})</option>
                    }
                  </select>
                </div>
                <div class="form-group">
                  <label>Expected Delivery Date</label>
                  <input type="date" [(ngModel)]="poExpectedDate" class="form-control" />
                </div>
              </div>

              <h4>Order Line Items</h4>
              <div class="line-items-wrapper">
                @for (item of poForm.items; track $index) {
                  <div class="line-item-row">
                    <input type="text" [(ngModel)]="item.title" placeholder="Book Title *" class="form-control item-title" />
                    <input type="text" [(ngModel)]="item.author" placeholder="Author" class="form-control item-author" />
                    <input type="text" [(ngModel)]="item.isbn" placeholder="ISBN" class="form-control item-isbn" />
                    <input type="number" [(ngModel)]="item.quantity" min="1" placeholder="Qty" class="form-control item-qty" />
                    <input type="number" [(ngModel)]="item.unitPrice" min="0" step="0.01" placeholder="Price" class="form-control item-price" />
                    <button type="button" class="btn btn-xs btn-danger" (click)="removePoItem($index)">✕</button>
                  </div>
                }
                <button type="button" class="btn btn-sm btn-outline mt-2" (click)="addPoItem()">+ Add Line Item</button>
              </div>

              <div class="form-group mt-3">
                <label>Order Notes / Terms</label>
                <textarea [(ngModel)]="poForm.notes" class="form-control" rows="2" placeholder="Delivery instructions, discounts, invoice terms..."></textarea>
              </div>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" (click)="showCreatePoModal = false">Cancel</button>
              <button type="button" class="btn btn-primary" (click)="savePurchaseOrder()">Create Purchase Order</button>
            </div>
          </div>
        </div>
      }

      <!-- MODAL: RECEIVE PURCHASE ORDER -->
      @if (showReceiveModal && activeReceivingPo) {
        <div class="modal-backdrop">
          <div class="modal-dialog modal-lg">
            <div class="modal-header">
              <h3>Goods Receiving: {{ activeReceivingPo.orderNumber }}</h3>
              <button type="button" class="close-btn" (click)="showReceiveModal = false">&times;</button>
            </div>
            <div class="modal-body">
              <div class="alert alert-info">
                Receiving items will automatically create physical <code>BookCopy</code> inventory records with generated unique accession numbers and barcodes.
              </div>

              <div class="form-row">
                <div class="form-group">
                  <label>Supplier Invoice #</label>
                  <input type="text" [(ngModel)]="receiveForm.invoiceNumber" class="form-control" placeholder="e.g. INV-2026-8812" />
                </div>
                <div class="form-group">
                  <label>Invoice Amount (USD)</label>
                  <input type="number" [(ngModel)]="receiveForm.invoiceAmount" class="form-control" step="0.01" />
                </div>
              </div>

              <h4>Received Items Verification</h4>
              <div class="table-responsive">
                <table class="table">
                  <thead>
                    <tr>
                      <th>Title</th>
                      <th>Ordered</th>
                      <th>Prev Received</th>
                      <th>Receiving Now *</th>
                      <th>Damaged/Rejected</th>
                      <th>Unit Cost</th>
                    </tr>
                  </thead>
                  <tbody>
                    @for (item of receiveForm.items; track item.purchaseOrderItemId) {
                      <tr>
                        <td><strong>{{ getItemTitle(item.purchaseOrderItemId) }}</strong></td>
                        <td>{{ getItemOrdered(item.purchaseOrderItemId) }}</td>
                        <td>{{ getItemPrevReceived(item.purchaseOrderItemId) }}</td>
                        <td>
                          <input type="number" [(ngModel)]="item.quantityReceived" min="0" [max]="getItemRemaining(item.purchaseOrderItemId)" class="form-control form-control-sm" />
                        </td>
                        <td>
                          <input type="number" [(ngModel)]="item.quantityRejected" min="0" class="form-control form-control-sm" />
                        </td>
                        <td>
                          <input type="number" [(ngModel)]="item.unitCost" min="0" step="0.01" class="form-control form-control-sm" />
                        </td>
                      </tr>
                    }
                  </tbody>
                </table>
              </div>

              <div class="form-group mt-3">
                <label>Receiving Notes</label>
                <textarea [(ngModel)]="receiveForm.notes" class="form-control" rows="2" placeholder="Condition notes, package integrity, discrepancies..."></textarea>
              </div>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" (click)="showReceiveModal = false">Cancel</button>
              <button type="button" class="btn btn-success" (click)="submitReceiving()">Confirm & Register Copies</button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .procurement-dashboard-container {
      padding: 1.5rem;
      max-width: 1400px;
      margin: 0 auto;
    }
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 2rem;
    }
    .header-titles h1 {
      margin: 0 0 0.5rem 0;
      font-size: 1.85rem;
      font-weight: 700;
    }
    .header-titles .subtitle {
      margin: 0;
      color: #64748b;
      font-size: 0.95rem;
    }
    .header-actions {
      display: flex;
      gap: 0.75rem;
    }
    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 1.25rem;
      margin-bottom: 2rem;
    }
    .kpi-card {
      display: flex;
      align-items: center;
      padding: 1.25rem;
      border-radius: 12px;
      background: #ffffff;
      border: 1px solid #e2e8f0;
      box-shadow: 0 2px 4px rgba(0,0,0,0.03);
    }
    .kpi-card.info { border-left: 5px solid #3b82f6; }
    .kpi-card.warning { border-left: 5px solid #f59e0b; }
    .kpi-card.accent { border-left: 5px solid #8b5cf6; }
    .kpi-card.success { border-left: 5px solid #10b981; }
    .kpi-icon {
      font-size: 2rem;
      margin-right: 1.25rem;
    }
    .kpi-content {
      display: flex;
      flex-direction: column;
    }
    .kpi-label {
      font-size: 0.85rem;
      color: #64748b;
      font-weight: 600;
    }
    .kpi-value {
      font-size: 1.6rem;
      font-weight: 700;
      margin: 0.25rem 0;
    }
    .kpi-meta {
      font-size: 0.75rem;
      color: #94a3b8;
    }
    .nav-tabs {
      display: flex;
      gap: 0.5rem;
      border-bottom: 2px solid #e2e8f0;
      margin-bottom: 1.5rem;
    }
    .tab-link {
      padding: 0.75rem 1.25rem;
      border: none;
      background: none;
      font-weight: 600;
      font-size: 0.95rem;
      color: #64748b;
      cursor: pointer;
      border-bottom: 3px solid transparent;
      margin-bottom: -2px;
      transition: all 0.2s;
    }
    .tab-link:hover {
      color: #0f172a;
    }
    .tab-link.active {
      color: #3b82f6;
      border-bottom-color: #3b82f6;
    }
    .table-toolbar {
      display: flex;
      justify-content: space-between;
      gap: 1rem;
      margin-bottom: 1.25rem;
    }
    .search-box {
      flex: 1;
      max-width: 450px;
    }
    .filter-group {
      display: flex;
      gap: 0.75rem;
    }
    .main-table {
      background: #ffffff;
      border-radius: 8px;
      border: 1px solid #e2e8f0;
      overflow: hidden;
    }
    .table {
      width: 100%;
      border-collapse: collapse;
    }
    .table th {
      background: #f8fafc;
      padding: 0.75rem 1rem;
      font-weight: 600;
      font-size: 0.85rem;
      color: #475569;
      text-align: left;
      border-bottom: 1px solid #e2e8f0;
    }
    .table td {
      padding: 0.85rem 1rem;
      border-bottom: 1px solid #f1f5f9;
      font-size: 0.9rem;
    }
    .status-badge {
      display: inline-block;
      padding: 0.25rem 0.6rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 600;
    }
    .badge-draft { background: #f1f5f9; color: #475569; }
    .badge-submitted { background: #e0f2fe; color: #0369a1; }
    .badge-approved { background: #dcfce7; color: #15803d; }
    .badge-issued { background: #ede9fe; color: #6d28d9; }
    .badge-partial { background: #fef3c7; color: #b45309; }
    .badge-completed { background: #ecfdf5; color: #047857; }
    .badge-cancelled { background: #fee2e2; color: #b91c1c; }
    .badge-success { background: #dcfce7; color: #15803d; }
    .badge-danger { background: #fee2e2; color: #b91c1c; }
    .action-buttons {
      display: flex;
      gap: 0.4rem;
    }
    .overview-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 1.5rem;
    }
    .overview-card {
      background: #ffffff;
      border-radius: 8px;
      border: 1px solid #e2e8f0;
      padding: 1.25rem;
    }
    .overview-card .card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1rem;
    }
    .overview-card h2 {
      margin: 0;
      font-size: 1.15rem;
      font-weight: 600;
    }
    .progress-cell {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
      font-size: 0.8rem;
    }
    .progress-bar {
      width: 100%;
      height: 6px;
      background: #e2e8f0;
      border-radius: 9999px;
      overflow: hidden;
    }
    .progress-fill {
      height: 100%;
      background: #10b981;
    }
    .receipt-item-list {
      margin: 0;
      padding-left: 1.2rem;
      font-size: 0.8rem;
    }
    /* Modals */
    .modal-backdrop {
      position: fixed;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background: rgba(15, 23, 42, 0.6);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 1050;
      padding: 1rem;
    }
    .modal-dialog {
      background: #ffffff;
      border-radius: 12px;
      width: 100%;
      max-width: 600px;
      max-height: 90vh;
      overflow-y: auto;
      box-shadow: 0 20px 25px -5px rgba(0,0,0,0.1);
    }
    .modal-dialog.modal-lg {
      max-width: 850px;
    }
    .modal-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1.25rem;
      border-bottom: 1px solid #e2e8f0;
    }
    .modal-header h3 {
      margin: 0;
      font-size: 1.25rem;
      font-weight: 600;
    }
    .close-btn {
      background: none;
      border: none;
      font-size: 1.5rem;
      cursor: pointer;
      color: #94a3b8;
    }
    .modal-body {
      padding: 1.25rem;
    }
    .modal-footer {
      display: flex;
      justify-content: flex-end;
      gap: 0.75rem;
      padding: 1rem 1.25rem;
      border-top: 1px solid #e2e8f0;
      background: #f8fafc;
    }
    .form-group {
      margin-bottom: 1rem;
    }
    .form-group label {
      display: block;
      margin-bottom: 0.35rem;
      font-size: 0.85rem;
      font-weight: 600;
      color: #334155;
    }
    .form-row {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 1rem;
    }
    .form-control {
      width: 100%;
      padding: 0.55rem 0.75rem;
      border: 1px solid #cbd5e1;
      border-radius: 6px;
      font-size: 0.9rem;
    }
    .line-item-row {
      display: grid;
      grid-template-columns: 2fr 1.5fr 1fr 0.8fr 0.9fr auto;
      gap: 0.5rem;
      margin-bottom: 0.5rem;
      align-items: center;
    }
    .btn {
      padding: 0.55rem 1rem;
      border-radius: 6px;
      font-weight: 600;
      font-size: 0.875rem;
      cursor: pointer;
      border: 1px solid transparent;
      display: inline-flex;
      align-items: center;
      gap: 0.35rem;
      transition: all 0.15s;
    }
    .btn-primary { background: #3b82f6; color: #fff; }
    .btn-secondary { background: #64748b; color: #fff; }
    .btn-success { background: #10b981; color: #fff; }
    .btn-accent { background: #8b5cf6; color: #fff; }
    .btn-outline { border-color: #cbd5e1; background: #fff; color: #334155; }
    .btn-danger-outline { border-color: #ef4444; background: #fff; color: #ef4444; }
    .btn-danger { background: #ef4444; color: #fff; }
    .btn-xs { padding: 0.25rem 0.5rem; font-size: 0.75rem; }
    .btn-sm { padding: 0.35rem 0.75rem; font-size: 0.8rem; }
    .font-mono { font-family: monospace; }
    .font-bold { font-weight: 700; }
    .text-right { text-align: right; }
    .text-center { text-align: center; }
    .text-muted { color: #64748b; }
    .alert-info {
      padding: 0.75rem 1rem;
      background: #eff6ff;
      border-left: 4px solid #3b82f6;
      border-radius: 4px;
      margin-bottom: 1rem;
      font-size: 0.85rem;
      color: #1e40af;
    }
  `]
})
export class ProcurementDashboardComponent implements OnInit {
  private readonly procurementService = inject(ProcurementService);
  private readonly toastService = inject(ToastService);

  activeTab: 'overview' | 'orders' | 'requests' | 'vendors' | 'receipts' = 'overview';

  dashboard = signal<ProcurementDashboardDto | null>(null);
  orders = signal<PurchaseOrderDto[]>([]);
  requests = signal<PurchaseRequestDto[]>([]);
  vendors = signal<VendorDto[]>([]);
  receipts = signal<GoodsReceiptDto[]>([]);

  orderSearch = '';
  orderStatusFilter = '';
  requestSearch = '';
  requestStatusFilter = '';
  vendorSearch = '';
  receiptSearch = '';

  // Modals state
  showVendorModal = false;
  vendorForm: CreateVendorRequest = { name: '', code: '' };

  showRequestModal = false;
  requestForm: CreatePurchaseRequestRequest = {
    branchId: '00000000-0000-0000-0000-000000000000',
    title: '',
    quantity: 1,
    estimatedCost: 0
  };

  showCreatePoModal = false;
  poExpectedDate = '';
  poForm: CreatePurchaseOrderRequest = {
    vendorId: '',
    branchId: '00000000-0000-0000-0000-000000000000',
    items: []
  };

  showReceiveModal = false;
  activeReceivingPo: PurchaseOrderDto | null = null;
  receiveForm: ReceivePurchaseOrderRequest = { items: [] };

  ngOnInit(): void {
    this.loadDashboard();
    this.loadVendors();
  }

  setTab(tab: 'overview' | 'orders' | 'requests' | 'vendors' | 'receipts'): void {
    this.activeTab = tab;
    if (tab === 'overview') this.loadDashboard();
    if (tab === 'orders') this.loadOrders();
    if (tab === 'requests') this.loadRequests();
    if (tab === 'vendors') this.loadVendors();
    if (tab === 'receipts') this.loadReceipts();
  }

  loadDashboard(): void {
    this.procurementService.getDashboard().subscribe({
      next: (data) => this.dashboard.set(data),
      error: () => this.toastService.error('Failed to load procurement dashboard.')
    });
  }

  loadOrders(): void {
    this.procurementService.getPurchaseOrders({
      search: this.orderSearch,
      status: this.orderStatusFilter || undefined
    }).subscribe({
      next: (res) => this.orders.set(res.items),
      error: () => this.toastService.error('Failed to load purchase orders.')
    });
  }

  loadRequests(): void {
    this.procurementService.getPurchaseRequests({
      search: this.requestSearch,
      status: this.requestStatusFilter || undefined
    }).subscribe({
      next: (res) => this.requests.set(res.items),
      error: () => this.toastService.error('Failed to load acquisition requests.')
    });
  }

  loadVendors(): void {
    this.procurementService.getVendors({ search: this.vendorSearch }).subscribe({
      next: (res) => this.vendors.set(res.items),
      error: () => this.toastService.error('Failed to load vendors.')
    });
  }

  loadReceipts(): void {
    this.procurementService.getGoodsReceipts({ search: this.receiptSearch }).subscribe({
      next: (res) => this.receipts.set(res.items),
      error: () => this.toastService.error('Failed to load goods receipts.')
    });
  }

  // Vendor actions
  openVendorModal(): void {
    this.vendorForm = { name: '', code: '' };
    this.showVendorModal = true;
  }

  saveVendor(): void {
    if (!this.vendorForm.name || !this.vendorForm.code) {
      this.toastService.warning('Name and code are required.');
      return;
    }
    this.procurementService.createVendor(this.vendorForm).subscribe({
      next: () => {
        this.toastService.success('Vendor registered successfully.');
        this.showVendorModal = false;
        this.loadVendors();
        this.loadDashboard();
      },
      error: (err) => this.toastService.error(err.error?.detail || 'Failed to register vendor.')
    });
  }

  deactivateVendor(id: string): void {
    if (confirm('Are you sure you want to deactivate this vendor?')) {
      this.procurementService.deactivateVendor(id).subscribe({
        next: () => {
          this.toastService.success('Vendor deactivated.');
          this.loadVendors();
          this.loadDashboard();
        },
        error: () => this.toastService.error('Failed to deactivate vendor.')
      });
    }
  }

  // Acquisition Request actions
  openRequestModal(): void {
    this.requestForm = {
      branchId: '00000000-0000-0000-0000-000000000000',
      title: '',
      quantity: 1,
      estimatedCost: 0
    };
    this.showRequestModal = true;
  }

  saveRequest(): void {
    if (!this.requestForm.title) {
      this.toastService.warning('Book title is required.');
      return;
    }
    this.procurementService.createPurchaseRequest(this.requestForm).subscribe({
      next: () => {
        this.toastService.success('Purchase request submitted.');
        this.showRequestModal = false;
        this.loadRequests();
        this.loadDashboard();
      },
      error: (err) => this.toastService.error(err.error?.detail || 'Failed to submit request.')
    });
  }

  reviewRequest(id: string, approved: boolean): void {
    const notes = prompt(`Enter review notes for ${approved ? 'Approval' : 'Rejection'}:`) ?? undefined;
    this.procurementService.reviewPurchaseRequest(id, { approved, notes }).subscribe({
      next: () => {
        this.toastService.success(`Request ${approved ? 'Approved' : 'Rejected'}.`);
        this.loadRequests();
        this.loadDashboard();
      },
      error: (err) => this.toastService.error(err.error?.detail || 'Review failed (Requester cannot approve their own request).')
    });
  }

  // Purchase Order actions
  openCreatePoModal(): void {
    this.poForm = {
      vendorId: this.vendors()[0]?.id ?? '',
      branchId: '00000000-0000-0000-0000-000000000000',
      items: [{ title: '', quantity: 1, unitPrice: 0 }]
    };
    this.showCreatePoModal = true;
  }

  addPoItem(): void {
    this.poForm.items.push({ title: '', quantity: 1, unitPrice: 0 });
  }

  removePoItem(index: number): void {
    if (this.poForm.items.length > 1) {
      this.poForm.items.splice(index, 1);
    }
  }

  savePurchaseOrder(): void {
    if (!this.poForm.vendorId) {
      this.toastService.warning('Please select a supplier.');
      return;
    }
    if (this.poForm.items.some(i => !i.title || i.quantity <= 0)) {
      this.toastService.warning('All items must have a valid title and quantity > 0.');
      return;
    }
    if (this.poExpectedDate) {
      this.poForm.expectedDeliveryDateUtc = new Date(this.poExpectedDate).toISOString();
    }
    this.procurementService.createPurchaseOrder(this.poForm).subscribe({
      next: () => {
        this.toastService.success('Purchase order created in Draft.');
        this.showCreatePoModal = false;
        this.loadOrders();
        this.loadDashboard();
      },
      error: (err) => this.toastService.error(err.error?.detail || 'Failed to create purchase order.')
    });
  }

  submitOrder(id: string): void {
    this.procurementService.submitPurchaseOrder(id).subscribe({
      next: () => {
        this.toastService.success('Order submitted for approval.');
        this.loadOrders();
        this.loadDashboard();
      },
      error: () => this.toastService.error('Failed to submit order.')
    });
  }

  approveOrder(id: string): void {
    this.procurementService.approvePurchaseOrder(id).subscribe({
      next: () => {
        this.toastService.success('Order approved.');
        this.loadOrders();
        this.loadDashboard();
      },
      error: () => this.toastService.error('Failed to approve order.')
    });
  }

  issueOrder(id: string): void {
    this.procurementService.issuePurchaseOrder(id).subscribe({
      next: () => {
        this.toastService.success('Order issued to vendor.');
        this.loadOrders();
        this.loadDashboard();
      },
      error: () => this.toastService.error('Failed to issue order.')
    });
  }

  cancelOrder(id: string): void {
    const reason = prompt('Reason for cancelling order:') ?? undefined;
    this.procurementService.cancelPurchaseOrder(id, reason).subscribe({
      next: () => {
        this.toastService.success('Purchase order cancelled.');
        this.loadOrders();
        this.loadDashboard();
      },
      error: () => this.toastService.error('Failed to cancel order.')
    });
  }

  // Receiving actions
  openReceiveModal(po: PurchaseOrderDto): void {
    this.activeReceivingPo = po;
    this.receiveForm = {
      invoiceNumber: '',
      invoiceAmount: 0,
      notes: '',
      items: po.items.map(i => ({
        purchaseOrderItemId: i.id,
        quantityReceived: Math.max(0, i.quantity - i.receivedQuantity),
        quantityRejected: 0,
        unitCost: i.unitPrice
      }))
    };
    this.showReceiveModal = true;
  }

  getItemTitle(id: string): string {
    return this.activeReceivingPo?.items.find(i => i.id === id)?.title ?? '';
  }

  getItemOrdered(id: string): number {
    return this.activeReceivingPo?.items.find(i => i.id === id)?.quantity ?? 0;
  }

  getItemPrevReceived(id: string): number {
    return this.activeReceivingPo?.items.find(i => i.id === id)?.receivedQuantity ?? 0;
  }

  getItemRemaining(id: string): number {
    const item = this.activeReceivingPo?.items.find(i => i.id === id);
    return item ? Math.max(0, item.quantity - item.receivedQuantity) : 0;
  }

  submitReceiving(): void {
    if (!this.activeReceivingPo) return;

    const totalReceiving = this.receiveForm.items.reduce((acc, i) => acc + (i.quantityReceived || 0), 0);
    if (totalReceiving <= 0) {
      this.toastService.warning('Please enter a received quantity greater than 0.');
      return;
    }

    this.procurementService.receivePurchaseOrder(this.activeReceivingPo.id, this.receiveForm).subscribe({
      next: (receipt) => {
        this.toastService.success(`Goods received under ${receipt.receiptNumber}. Physical copies registered!`);
        this.showReceiveModal = false;
        this.activeReceivingPo = null;
        this.loadOrders();
        this.loadReceipts();
        this.loadDashboard();
      },
      error: (err) => this.toastService.error(err.error?.detail || 'Failed to receive shipment.')
    });
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Draft': return 'badge-draft';
      case 'Submitted': return 'badge-submitted';
      case 'Approved': return 'badge-approved';
      case 'Issued': return 'badge-issued';
      case 'PartiallyReceived': return 'badge-partial';
      case 'Completed': return 'badge-completed';
      case 'Cancelled': return 'badge-cancelled';
      case 'Pending': return 'badge-submitted';
      case 'Rejected': return 'badge-cancelled';
      default: return 'badge-draft';
    }
  }
}
