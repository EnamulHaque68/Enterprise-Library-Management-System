import { Routes } from '@angular/router';
import { MembersListComponent } from './members-list.component';
import { MemberFormComponent } from './member-form.component';
import { MemberDetailComponent } from './member-detail.component';
import { MembershipTypesComponent } from './membership-types.component';

export const MEMBERS_ROUTES: Routes = [
  {
    path: '',
    component: MembersListComponent,
    title: 'Patron Directory | LMS'
  },
  {
    path: 'register',
    component: MemberFormComponent,
    title: 'Register Patron | LMS'
  },
  {
    path: 'types',
    component: MembershipTypesComponent,
    title: 'Membership Types & Policies | LMS'
  },
  {
    path: ':id',
    component: MemberDetailComponent,
    title: 'Patron Profile | LMS'
  },
  {
    path: ':id/edit',
    component: MemberFormComponent,
    title: 'Edit Patron Profile | LMS'
  }
];
