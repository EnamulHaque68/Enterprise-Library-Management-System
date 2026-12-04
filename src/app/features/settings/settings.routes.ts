import { Routes } from '@angular/router';
import { SettingsDashboardComponent } from './settings-dashboard.component';

export const SETTINGS_ROUTES: Routes = [
  {
    path: '',
    component: SettingsDashboardComponent,
    title: 'System Settings & Library Policies | LMS'
  }
];
