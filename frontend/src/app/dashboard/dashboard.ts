import { Component } from '@angular/core';
import { StockPrices } from '../stock-prices/stock-prices';

@Component({
  selector: 'app-dashboard',
  imports: [StockPrices],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard {

}
