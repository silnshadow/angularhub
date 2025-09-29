import { Component } from '@angular/core';
import { StockPricesService, Stock } from './stock-prices.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-stock-prices',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './stock-prices.html',
  styleUrl: './stock-prices.scss'
})
export class StockPrices {
  stockPrices: Stock[] = [];

  constructor(private stockPricesService: StockPricesService, private router: Router) {}

  ngOnInit() {
    this.stockPricesService.getStockPrices().subscribe(data => {
      this.stockPrices = data;
    });
    this.stockPricesService.getStockStream().subscribe((stock: any) => {
      // Normalize PascalCase to camelCase for SSE payloads
      const parsedStock: Stock = {
        stockId: stock.stockId ?? stock["StockId"],
        stockPrice: stock.stockPrice ?? stock["StockPrice"],
        stockName: stock.stockName ?? stock["StockName"],
        stockIssueDate: stock.stockIssueDate
          ? new Date(stock.stockIssueDate)
          : stock["StockIssueDate"]
            ? new Date(stock["StockIssueDate"]) 
            : new Date(),
        stockCode: stock.stockCode ?? stock["StockCode"]
      };
      this.stockPrices = [parsedStock, ...this.stockPrices];
    });
  }

  onStockClick(stock: Stock) {
    this.router.navigate(['/stock', stock.stockId]);
  }
}
