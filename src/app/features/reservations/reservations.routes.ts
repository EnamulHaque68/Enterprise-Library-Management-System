import { Routes } from '@angular/router';
import { ReservationsDashboardComponent } from './reservations-dashboard.component';
import { ReadyForPickupComponent } from './ready-for-pickup.component';

export const RESERVATION_ROUTES: Routes = [
  {
    path: '',
    component: ReservationsDashboardComponent,
    title: 'Reservations & Queue | LMS'
  },
  {
    path: 'ready-for-pickup',
    component: ReadyForPickupComponent,
    title: 'Hold Shelf Pickup | LMS'
  }
];
