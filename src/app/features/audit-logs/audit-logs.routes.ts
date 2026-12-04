import { Routes } from '@angular/router';
import { AuditLogsDashboardComponent } from './audit-logs-dashboard.component';

export const AUDIT_LOGS_ROUTES: Routes = [
  {
    path: '',
    component: AuditLogsDashboardComponent,
    title: 'Audit Logs & Activity Trail | LMS'
  }
];
