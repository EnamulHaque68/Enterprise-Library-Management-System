export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface BookCopy {
  id: string;
  tenantId: string;
  bookId: string;
  bookTitle: string;
  bookISBN?: string;
  bookEdition?: string;
  classificationNumber?: string;
  branchId: string;
  branchName: string;
  locationId?: string;
  locationCode?: string;
  locationName?: string;
  accessionNumber: string;
  barcode: string;
  status: string;
  condition: string;
  price: number;
  acquisitionDate: string;
  acquisitionSource?: string;
  notes?: string;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc?: string;
}

export interface CreateBookCopyRequest {
  bookId: string;
  branchId: string;
  locationId?: string;
  accessionNumber?: string;
  barcode?: string;
  condition?: string;
  price: number;
  acquisitionDate?: string;
  acquisitionSource?: string;
  notes?: string;
}

export interface UpdateBookCopyRequest {
  locationId?: string;
  condition: string;
  price: number;
  acquisitionSource?: string;
  notes?: string;
  isActive: boolean;
}

export interface UpdateCopyStatusRequest {
  status: string;
  reason?: string;
  notes?: string;
}

export interface UpdateCopyConditionRequest {
  condition: string;
  reason?: string;
  notes?: string;
}

export interface MoveCopyRequest {
  destinationBranchId: string;
  destinationLocationId?: string;
  reason?: string;
  notes?: string;
}

export interface WithdrawCopyRequest {
  reason: string;
  notes?: string;
}

export interface BookCopyFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  bookId?: string;
  branchId?: string;
  locationId?: string;
  status?: string;
  condition?: string;
  barcode?: string;
  accessionNumber?: string;
}

export interface CopyStatusHistory {
  id: string;
  bookCopyId: string;
  fromStatus: string;
  toStatus: string;
  reason?: string;
  changedBy?: string;
  changedAtUtc: string;
}

export interface AccessionRecord {
  bookCopyId: string;
  accessionNumber: string;
  barcode: string;
  bookId: string;
  bookTitle: string;
  bookISBN?: string;
  branchId: string;
  branchName: string;
  locationId?: string;
  locationName?: string;
  status: string;
  condition: string;
  price: number;
  acquisitionDate: string;
  acquisitionSource?: string;
  registeredAtUtc: string;
}

export interface AccessionFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  branchId?: string;
  year?: number;
  prefix?: string;
}

export interface GenerateAccessionNumberRequest {
  prefix?: string;
  year?: number;
}

export interface RegisterAccessionRequest {
  bookId: string;
  branchId: string;
  locationId?: string;
  customAccessionNumber?: string;
  customBarcode?: string;
  price: number;
  acquisitionSource?: string;
  condition?: string;
  notes?: string;
}

export interface BarcodeDetails {
  barcode: string;
  bookCopyId: string;
  accessionNumber: string;
  bookId: string;
  bookTitle: string;
  bookISBN?: string;
  classificationNumber?: string;
  branchId: string;
  branchName: string;
  locationName?: string;
  status: string;
  condition: string;
}

export interface AssignBarcodeRequest {
  bookCopyId: string;
  barcode: string;
  reason?: string;
}

export interface BarcodePrintLabel {
  barcode: string;
  accessionNumber: string;
  bookTitle: string;
  authorName?: string;
  classificationNumber?: string;
  branchName: string;
  symbology: string;
  printedAtUtc: string;
}

export interface PhysicalLocation {
  id: string;
  tenantId: string;
  branchId: string;
  branchName: string;
  code: string;
  name: string;
  floor?: string;
  aisle?: string;
  room?: string;
  copyCount: number;
  createdAtUtc: string;
}

export interface CreatePhysicalLocationRequest {
  branchId: string;
  code: string;
  name: string;
  floor?: string;
  aisle?: string;
  room?: string;
}

export interface UpdatePhysicalLocationRequest {
  name: string;
  floor?: string;
  aisle?: string;
  room?: string;
}

export interface PhysicalLocationFilterRequest {
  branchId?: string;
  search?: string;
  floor?: string;
}

export interface InventoryTransaction {
  id: string;
  tenantId: string;
  bookCopyId: string;
  accessionNumber: string;
  barcode: string;
  bookTitle: string;
  transactionType: string;
  sourceBranchId?: string;
  sourceBranchName?: string;
  destinationBranchId?: string;
  destinationBranchName?: string;
  sourceLocationId?: string;
  sourceLocationName?: string;
  destinationLocationId?: string;
  destinationLocationName?: string;
  previousStatus?: string;
  newStatus?: string;
  previousCondition?: string;
  newCondition?: string;
  performedBy?: string;
  transactionDateUtc: string;
  reason?: string;
  notes?: string;
}

export interface CreateInventoryAdjustmentRequest {
  bookCopyId: string;
  adjustmentType: string;
  newStatus?: string;
  newCondition?: string;
  reason: string;
  notes?: string;
}

export interface InventoryTransactionFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  bookCopyId?: string;
  branchId?: string;
  transactionType?: string;
  fromDate?: string;
  toDate?: string;
}

export interface InventorySummary {
  totalCopies: number;
  availableCopies: number;
  issuedCopies: number;
  reservedCopies: number;
  underRepairCopies: number;
  lostCopies: number;
  damagedCopies: number;
  withdrawnCopies: number;
  inTransitCopies: number;
  branchSummaries: BranchInventorySummary[];
}

export interface BranchInventorySummary {
  branchId: string;
  branchName: string;
  totalCopies: number;
  availableCopies: number;
  issuedCopies: number;
  lostOrDamagedCopies: number;
}

export interface StocktakeSession {
  id: string;
  tenantId: string;
  branchId: string;
  branchName: string;
  title: string;
  startedAtUtc: string;
  completedAtUtc?: string;
  status: string;
  conductedBy?: string;
  notes?: string;
  totalExpected: number;
  totalScanned: number;
  matchedCount: number;
  misplacedCount: number;
  missingCount: number;
  unexpectedCount: number;
}

export interface StocktakeItem {
  id: string;
  stocktakeSessionId: string;
  bookCopyId: string;
  accessionNumber: string;
  barcode: string;
  bookTitle: string;
  scannedAtUtc: string;
  scannedBy?: string;
  expectedLocationId?: string;
  expectedLocationName?: string;
  foundLocationId?: string;
  foundLocationName?: string;
  discrepancyStatus: string;
  notes?: string;
}

export interface CreateStocktakeRequest {
  branchId: string;
  title: string;
  notes?: string;
}

export interface ScanStocktakeItemRequest {
  barcode: string;
  currentLocationId?: string;
  notes?: string;
}

export interface FinalizeStocktakeRequest {
  markMissingAsLost: boolean;
  notes?: string;
}

export interface StocktakeFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  status?: string;
}
