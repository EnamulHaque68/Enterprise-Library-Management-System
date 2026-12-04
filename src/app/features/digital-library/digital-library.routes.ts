import { Routes } from '@angular/router';
import { DigitalDashboardComponent } from './digital-dashboard.component';
import { authGuard } from '../../core/guards/auth.guard';

export const DIGITAL_LIBRARY_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        component: DigitalDashboardComponent,
        title: 'Digital Library & Resources | LMS'
      }
    ]
  }
];
