import { Routes } from '@angular/router';
import { CirculationDeskComponent } from './circulation-desk.component';
import { ActiveLoansComponent } from './active-loans.component';
import { OverdueLoansComponent } from './overdue-loans.component';

export const CIRCULATION_ROUTES: Routes = [
  {
    path: '',
    component: CirculationDeskComponent,
    title: 'Circulation Desk | LMS'
  },
  {
    path: 'loans',
    component: ActiveLoansComponent,
    title: 'Active & Historical Loans | LMS'
  },
  {
    path: 'overdue',
    component: OverdueLoansComponent,
    title: 'Overdue Tracker | LMS'
  }
];
