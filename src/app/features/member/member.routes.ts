import { Routes } from '@angular/router';
import { authGuard } from '../../core/guards/auth.guard';
import { MemberHomeComponent } from './member-home.component';
import { MemberProfileComponent } from './member-profile.component';
import { MemberMembershipComponent } from './member-membership.component';
import { MemberLoansComponent } from './member-loans.component';
import { MemberReservationsComponent } from './member-reservations.component';
import { MemberFinanceComponent } from './member-finance.component';
import { MemberNotificationsComponent } from './member-notifications.component';
import { MemberSecurityComponent } from './member-security.component';
import { MemberDigitalCatalogComponent } from './member-digital-catalog.component';
import { MemberEventsComponent } from './member-events.component';
import { MemberReadingProgramsComponent } from './member-reading-programs.component';

export const MEMBER_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        component: MemberHomeComponent,
        title: 'Member Dashboard | LMS'
      },
      {
        path: 'profile',
        component: MemberProfileComponent,
        title: 'My Profile | LMS'
      },
      {
        path: 'membership',
        component: MemberMembershipComponent,
        title: 'My Membership | LMS'
      },
      {
        path: 'loans',
        component: MemberLoansComponent,
        title: 'My Loans & Renewals | LMS'
      },
      {
        path: 'reservations',
        component: MemberReservationsComponent,
        title: 'Holds & Reservations | LMS'
      },
      {
        path: 'finance',
        component: MemberFinanceComponent,
        title: 'Fines & Payments | LMS'
      },
      {
        path: 'notifications',
        component: MemberNotificationsComponent,
        title: 'Notifications & Preferences | LMS'
      },
      {
        path: 'security',
        component: MemberSecurityComponent,
        title: 'Account Security | LMS'
      },
      {
        path: 'digital',
        component: MemberDigitalCatalogComponent,
        title: 'Digital Library & Resources | LMS'
      },
      {
        path: 'events',
        component: MemberEventsComponent,
        title: 'Library Events & Workshops | LMS'
      },
      {
        path: 'reading-programs',
        component: MemberReadingProgramsComponent,
        title: 'Reading Programs & Challenges | LMS'
      }
    ]
  }
];
