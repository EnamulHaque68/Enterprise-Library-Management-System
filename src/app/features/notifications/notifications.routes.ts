import { Routes } from '@angular/router';
import { NotificationCenterComponent } from './notification-center.component';

export const NOTIFICATION_ROUTES: Routes = [
  {
    path: '',
    component: NotificationCenterComponent,
    title: 'Notification Center | LMS'
  }
];
