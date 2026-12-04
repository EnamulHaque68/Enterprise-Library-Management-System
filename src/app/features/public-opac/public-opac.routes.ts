import { Routes } from '@angular/router';
import { OpacHomeComponent } from './opac-home.component';
import { OpacSearchComponent } from './opac-search.component';
import { OpacBookDetailComponent } from './opac-book-detail.component';
import { OpacBrowseComponent } from './opac-browse.component';

export const PUBLIC_OPAC_ROUTES: Routes = [
  {
    path: '',
    component: OpacHomeComponent,
    title: 'Public Catalog | OPAC'
  },
  {
    path: 'search',
    component: OpacSearchComponent,
    title: 'Search Catalog | OPAC'
  },
  {
    path: 'books/:id',
    component: OpacBookDetailComponent,
    title: 'Book Details | OPAC'
  },
  {
    path: 'authors/:id',
    component: OpacBrowseComponent,
    title: 'Author Profile | OPAC'
  },
  {
    path: 'publishers/:id',
    component: OpacBrowseComponent,
    title: 'Publisher Profile | OPAC'
  }
];
