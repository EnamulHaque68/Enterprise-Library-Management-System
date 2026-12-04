import { Routes } from '@angular/router';
import { InstitutionAdminHomeComponent } from './institution-admin-home.component';

export const INSTITUTION_ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: InstitutionAdminHomeComponent,
    title: 'Institution Admin | LMS'
  }
];
