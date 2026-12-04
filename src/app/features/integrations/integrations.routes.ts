import { Routes } from '@angular/router';

export const INTEGRATION_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./integration-dashboard.component').then(m => m.IntegrationDashboardComponent)
  }
];
