import { Routes } from '@angular/router';

export const SEARCH_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./global-search.component').then(m => m.GlobalSearchComponent)
  }
];
