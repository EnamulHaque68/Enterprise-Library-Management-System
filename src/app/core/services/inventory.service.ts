import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  PagedList,
  BookCopy,
  CreateBookCopyRequest,
  UpdateBookCopyRequest,
  UpdateCopyStatusRequest,
  UpdateCopyConditionRequest,
  MoveCopyRequest,
  WithdrawCopyRequest,
  BookCopyFilterRequest,
  CopyStatusHistory,
  AccessionRecord,
  AccessionFilterRequest,
  GenerateAccessionNumberRequest,
  RegisterAccessionRequest,
  BarcodeDetails,
  AssignBarcodeRequest,
  BarcodePrintLabel,
  PhysicalLocation,
  CreatePhysicalLocationRequest,
  UpdatePhysicalLocationRequest,
  PhysicalLocationFilterRequest,
  InventoryTransaction,
  CreateInventoryAdjustmentRequest,
  InventoryTransactionFilterRequest,
  InventorySummary,
  StocktakeSession,
  StocktakeItem,
  CreateStocktakeRequest,
  ScanStocktakeItemRequest,
  FinalizeStocktakeRequest,
  StocktakeFilterRequest
} from '../models/inventory.models';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  // --- Book Copies ---
  getCopies(filter?: BookCopyFilterRequest): Observable<PagedList<BookCopy>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.bookId) params = params.set('bookId', filter.bookId);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.locationId) params = params.set('locationId', filter.locationId);
      if (filter.status) params = params.set('status', filter.status);
      if (filter.condition) params = params.set('condition', filter.condition);
      if (filter.barcode) params = params.set('barcode', filter.barcode);
      if (filter.accessionNumber) params = params.set('accessionNumber', filter.accessionNumber);
    }
    return this.http.get<PagedList<BookCopy>>(`${this.apiUrl}/book-copies`, { params });
  }

  getCopyById(id: string): Observable<BookCopy> {
    return this.http.get<BookCopy>(`${this.apiUrl}/book-copies/${id}`);
  }

  getCopyByBarcode(barcode: string): Observable<BookCopy> {
    return this.http.get<BookCopy>(`${this.apiUrl}/book-copies/by-barcode/${encodeURIComponent(barcode)}`);
  }

  getCopyByAccession(accessionNumber: string): Observable<BookCopy> {
    return this.http.get<BookCopy>(`${this.apiUrl}/book-copies/by-accession/${encodeURIComponent(accessionNumber)}`);
  }

  getCopiesByBookId(bookId: string): Observable<BookCopy[]> {
    return this.http.get<BookCopy[]>(`${this.apiUrl}/book-copies/book/${bookId}`);
  }

  createCopy(request: CreateBookCopyRequest): Observable<BookCopy> {
    return this.http.post<BookCopy>(`${this.apiUrl}/book-copies`, request);
  }

  updateCopy(id: string, request: UpdateBookCopyRequest): Observable<BookCopy> {
    return this.http.put<BookCopy>(`${this.apiUrl}/book-copies/${id}`, request);
  }

  updateStatus(id: string, request: UpdateCopyStatusRequest): Observable<BookCopy> {
    return this.http.patch<BookCopy>(`${this.apiUrl}/book-copies/${id}/status`, request);
  }

  updateCondition(id: string, request: UpdateCopyConditionRequest): Observable<BookCopy> {
    return this.http.patch<BookCopy>(`${this.apiUrl}/book-copies/${id}/condition`, request);
  }

  moveCopy(id: string, request: MoveCopyRequest): Observable<BookCopy> {
    return this.http.post<BookCopy>(`${this.apiUrl}/book-copies/${id}/move`, request);
  }

  withdrawCopy(id: string, request: WithdrawCopyRequest): Observable<BookCopy> {
    return this.http.patch<BookCopy>(`${this.apiUrl}/book-copies/${id}/withdraw`, request);
  }

  getStatusHistory(id: string): Observable<CopyStatusHistory[]> {
    return this.http.get<CopyStatusHistory[]>(`${this.apiUrl}/book-copies/${id}/history`);
  }

  getCopyTransactions(id: string): Observable<InventoryTransaction[]> {
    return this.http.get<InventoryTransaction[]>(`${this.apiUrl}/book-copies/${id}/transactions`);
  }

  deleteCopy(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/book-copies/${id}`);
  }

  // --- Accessions ---
  getAccessions(filter?: AccessionFilterRequest): Observable<PagedList<AccessionRecord>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.year) params = params.set('year', filter.year.toString());
      if (filter.prefix) params = params.set('prefix', filter.prefix);
    }
    return this.http.get<PagedList<AccessionRecord>>(`${this.apiUrl}/accessions`, { params });
  }

  getAccessionByNumber(accessionNumber: string): Observable<AccessionRecord> {
    return this.http.get<AccessionRecord>(`${this.apiUrl}/accessions/by-number/${encodeURIComponent(accessionNumber)}`);
  }

  generateAccessionNumber(request: GenerateAccessionNumberRequest): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/accessions/generate-number`, request);
  }

  registerAccession(request: RegisterAccessionRequest): Observable<BookCopy> {
    return this.http.post<BookCopy>(`${this.apiUrl}/accessions`, request);
  }

  // --- Barcodes ---
  getBarcodeDetails(barcode: string): Observable<BarcodeDetails> {
    return this.http.get<BarcodeDetails>(`${this.apiUrl}/barcodes/${encodeURIComponent(barcode)}`);
  }

  assignBarcode(request: AssignBarcodeRequest): Observable<BookCopy> {
    return this.http.post<BookCopy>(`${this.apiUrl}/barcodes/assign`, request);
  }

  generateBarcodeLabel(barcode: string): Observable<BarcodePrintLabel> {
    return this.http.get<BarcodePrintLabel>(`${this.apiUrl}/barcodes/${encodeURIComponent(barcode)}/print-label`);
  }

  // --- Physical Locations ---
  getLocations(filter?: PhysicalLocationFilterRequest): Observable<PhysicalLocation[]> {
    let params = new HttpParams();
    if (filter) {
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.search) params = params.set('search', filter.search);
      if (filter.floor) params = params.set('floor', filter.floor);
    }
    return this.http.get<PhysicalLocation[]>(`${this.apiUrl}/physical-locations`, { params });
  }

  getLocationById(id: string): Observable<PhysicalLocation> {
    return this.http.get<PhysicalLocation>(`${this.apiUrl}/physical-locations/${id}`);
  }

  getCopiesAtLocation(id: string): Observable<BookCopy[]> {
    return this.http.get<BookCopy[]>(`${this.apiUrl}/physical-locations/${id}/copies`);
  }

  createLocation(request: CreatePhysicalLocationRequest): Observable<PhysicalLocation> {
    return this.http.post<PhysicalLocation>(`${this.apiUrl}/physical-locations`, request);
  }

  updateLocation(id: string, request: UpdatePhysicalLocationRequest): Observable<PhysicalLocation> {
    return this.http.put<PhysicalLocation>(`${this.apiUrl}/physical-locations/${id}`, request);
  }

  deleteLocation(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/physical-locations/${id}`);
  }

  // --- Inventory Transactions ---
  getInventoryTransactions(filter?: InventoryTransactionFilterRequest): Observable<PagedList<InventoryTransaction>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.bookCopyId) params = params.set('bookCopyId', filter.bookCopyId);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.transactionType) params = params.set('transactionType', filter.transactionType);
      if (filter.fromDate) params = params.set('fromDate', filter.fromDate);
      if (filter.toDate) params = params.set('toDate', filter.toDate);
    }
    return this.http.get<PagedList<InventoryTransaction>>(`${this.apiUrl}/inventory/transactions`, { params });
  }

  recordAdjustment(request: CreateInventoryAdjustmentRequest): Observable<InventoryTransaction> {
    return this.http.post<InventoryTransaction>(`${this.apiUrl}/inventory/adjustments`, request);
  }

  getInventorySummary(): Observable<InventorySummary> {
    return this.http.get<InventorySummary>(`${this.apiUrl}/inventory/summary`);
  }

  // --- Stocktakes ---
  getStocktakes(filter?: StocktakeFilterRequest): Observable<PagedList<StocktakeSession>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.status) params = params.set('status', filter.status);
    }
    return this.http.get<PagedList<StocktakeSession>>(`${this.apiUrl}/stocktakes`, { params });
  }

  getStocktakeById(id: string): Observable<StocktakeSession> {
    return this.http.get<StocktakeSession>(`${this.apiUrl}/stocktakes/${id}`);
  }

  createStocktake(request: CreateStocktakeRequest): Observable<StocktakeSession> {
    return this.http.post<StocktakeSession>(`${this.apiUrl}/stocktakes`, request);
  }

  scanItem(sessionId: string, request: ScanStocktakeItemRequest): Observable<StocktakeItem> {
    return this.http.post<StocktakeItem>(`${this.apiUrl}/stocktakes/${sessionId}/items`, request);
  }

  getDiscrepancies(sessionId: string): Observable<StocktakeItem[]> {
    return this.http.get<StocktakeItem[]>(`${this.apiUrl}/stocktakes/${sessionId}/discrepancies`);
  }

  finalizeStocktake(sessionId: string, request: FinalizeStocktakeRequest): Observable<StocktakeSession> {
    return this.http.post<StocktakeSession>(`${this.apiUrl}/stocktakes/${sessionId}/finalize`, request);
  }
}

