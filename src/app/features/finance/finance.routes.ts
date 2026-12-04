import { Routes } from '@angular/router';

export const FINANCE_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./financial-dashboard.component').then(m => m.FinancialDashboardComponent),
    title: 'Financial Management | LMS'
  },
  {
    path: 'payments',
    loadComponent: () =>
      import('./payment-history.component').then(m => m.PaymentHistoryComponent),
    title: 'Payment History & Receipts | LMS'
  }
];
