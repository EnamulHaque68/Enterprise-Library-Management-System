import { Routes } from '@angular/router';

export const IMPORT_EXPORT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./import-export-dashboard.component').then(m => m.ImportExportDashboardComponent)
  }
];
