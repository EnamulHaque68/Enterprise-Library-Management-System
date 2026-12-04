import { Routes } from '@angular/router';
import { AdminLayoutComponent } from './layouts/admin-layout/admin-layout.component';
import { PublicLayoutComponent } from './layouts/public-layout/public-layout.component';
import { AuthLayoutComponent } from './layouts/auth-layout/auth-layout.component';
import { MemberLayoutComponent } from './layouts/member-layout/member-layout.component';
import { NotFoundComponent } from './features/error-pages/not-found.component';
import { UnauthorizedComponent } from './features/error-pages/unauthorized.component';
import { ForbiddenComponent } from './features/error-pages/forbidden.component';
import { authGuard } from './core/guards/auth.guard';
import { permissionGuard } from './core/guards/permission.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  // Public OPAC Catalog (Default route for open access)
  {
    path: '',
    component: PublicLayoutComponent,
    children: [
      {
        path: '',
        redirectTo: 'opac',
        pathMatch: 'full'
      },
      {
        path: 'opac',
        loadChildren: () => import('./features/public-opac/public-opac.routes').then(m => m.PUBLIC_OPAC_ROUTES)
      }
    ]
  },

  // Authentication Layout Shell
  {
    path: 'auth',
    component: AuthLayoutComponent,
    children: [
      {
        path: '',
        loadChildren: () => import('./features/auth/auth.routes').then(m => m.AUTH_ROUTES)
      }
    ]
  },

  // Staff / Admin Layout Shell (Platform Admin, Institution Admin, Librarian Desk)
  {
    path: '',
    component: AdminLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'platform-admin',
        canActivate: [roleGuard],
        data: { role: ['SuperAdmin', 'PlatformAdmin'] },
        loadChildren: () => import('./features/platform-admin/platform-admin.routes').then(m => m.PLATFORM_ADMIN_ROUTES)
      },
      {
        path: 'institution-admin',
        canActivate: [roleGuard],
        data: { role: ['SuperAdmin', 'InstitutionAdmin'] },
        loadChildren: () => import('./features/institution-admin/institution-admin.routes').then(m => m.INSTITUTION_ADMIN_ROUTES)
      },
      {
        path: 'librarian',
        canActivate: [roleGuard],
        data: { role: ['SuperAdmin', 'InstitutionAdmin', 'Librarian'] },
        loadChildren: () => import('./features/librarian/librarian.routes').then(m => m.LIBRARIAN_ROUTES)
      },
      {
        path: 'members',
        loadChildren: () => import('./features/members/members.routes').then(m => m.MEMBERS_ROUTES)
      },
      {
        path: 'circulation',
        loadChildren: () => import('./features/circulation/circulation.routes').then(m => m.CIRCULATION_ROUTES)
      },
      {
        path: 'reservations',
        loadChildren: () => import('./features/reservations/reservations.routes').then(m => m.RESERVATION_ROUTES)
      },
      {
        path: 'finance',
        loadChildren: () => import('./features/finance/finance.routes').then(m => m.FINANCE_ROUTES)
      },
      {
        path: 'procurement',
        loadChildren: () => import('./features/procurement/procurement.routes').then(m => m.PROCUREMENT_ROUTES)
      },
      {
        path: 'notifications',
        loadChildren: () => import('./features/notifications/notifications.routes').then(m => m.NOTIFICATION_ROUTES)
      },
      {
        path: 'digital-library',
        loadChildren: () => import('./features/digital-library/digital-library.routes').then(m => m.DIGITAL_LIBRARY_ROUTES)
      },
      {
        path: 'events',
        loadChildren: () => import('./features/events/events.routes').then(m => m.EVENTS_ROUTES)
      },
      {
        path: 'search',
        loadChildren: () => import('./features/search/search.routes').then(m => m.SEARCH_ROUTES)
      },
      {
        path: 'import-export',
        loadChildren: () => import('./features/import-export/import-export.routes').then(m => m.IMPORT_EXPORT_ROUTES)
      },
      {
        path: 'integrations',
        loadChildren: () => import('./features/integrations/integrations.routes').then(m => m.INTEGRATION_ROUTES)
      },
      {
        path: 'reports',
        loadChildren: () => import('./features/reports/reports.routes').then(m => m.REPORTS_ROUTES)
      },
      {
        path: 'analytics',
        loadChildren: () => import('./features/analytics/analytics.routes').then(m => m.ANALYTICS_ROUTES)
      },
      {
        path: 'audit-logs',
        canActivate: [permissionGuard],
        data: { permission: 'AuditLogs.View' },
        loadChildren: () => import('./features/audit-logs/audit-logs.routes').then(m => m.AUDIT_LOGS_ROUTES)
      },
      {
        path: 'settings',
        canActivate: [permissionGuard],
        data: { permission: ['Settings.View', 'Settings.Manage'] },
        loadChildren: () => import('./features/settings/settings.routes').then(m => m.SETTINGS_ROUTES)
      }
    ]
  },

  // Member Portal Layout Shell
  {
    path: 'member',
    component: MemberLayoutComponent,
    children: [
      {
        path: '',
        loadChildren: () => import('./features/member/member.routes').then(m => m.MEMBER_ROUTES)
      }
    ]
  },

  // System & Security Error Pages
  {
    path: 'unauthorized',
    component: UnauthorizedComponent,
    title: 'Unauthorized (401) | LMS'
  },
  {
    path: 'forbidden',
    component: ForbiddenComponent,
    title: 'Forbidden (403) | LMS'
  },
  {
    path: '404',
    component: NotFoundComponent,
    title: 'Page Not Found (404) | LMS'
  },
  {
    path: '**',
    component: NotFoundComponent,
    title: 'Page Not Found (404) | LMS'
  }
];
