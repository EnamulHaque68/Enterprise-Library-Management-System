import { Routes } from '@angular/router';
import { LibrarianHomeComponent } from './librarian-home.component';

export const LIBRARIAN_ROUTES: Routes = [
  {
    path: '',
    component: LibrarianHomeComponent,
    title: 'Librarian Desk | LMS'
  }
];
