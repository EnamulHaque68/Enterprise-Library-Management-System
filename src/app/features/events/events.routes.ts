import { Routes } from '@angular/router';
import { EventsDashboardComponent } from './events-dashboard.component';
import { authGuard } from '../../core/guards/auth.guard';

export const EVENTS_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        component: EventsDashboardComponent,
        title: 'Events & Reading Programs | LMS'
      }
    ]
  }
];
