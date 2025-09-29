import { Routes } from '@angular/router';
import { Dashboard } from './dashboard/dashboard';
import { StockDetails } from './stock-details/stock-details';

export const routes: Routes = [
  { path: '', component: Dashboard },
  { path: 'stock/:id', component: StockDetails },
  { path: '**', redirectTo: '' }
];
