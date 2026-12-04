import { Routes } from '@angular/router';
import { PlatformAdminHomeComponent } from './platform-admin-home.component';

export const PLATFORM_ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: PlatformAdminHomeComponent,
    title: 'Platform Super Admin | LMS'
  }
];
