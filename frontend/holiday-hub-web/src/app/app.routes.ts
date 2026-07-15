import { Routes } from '@angular/router';
import { HolidayListComponent } from './features/holidays/holiday-list.component';

export const routes: Routes = [
  { path: 'holidays', component: HolidayListComponent },
  { path: '', pathMatch: 'full', redirectTo: 'holidays' }
];
