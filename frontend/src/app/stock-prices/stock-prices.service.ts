import { Injectable, NgZone } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, Subject } from 'rxjs';


export interface Stock {
    stockId: number;
    stockPrice: number;
    stockName: string;
    stockIssueDate: Date;
    stockCode: string;
}

@Injectable({ providedIn: 'root' })
export class StockPricesService {
  private apiUrl = 'http://localhost:5126/stock';
  private sseUrl = 'http://localhost:5126/stock/stream';

  constructor(private http: HttpClient, private ngZone: NgZone) {}

  getStockPrices(): Observable<Stock[]> {
    return this.http.get<Stock[]>(this.apiUrl);
  }

  getStockStream(): Observable<Stock> {
    const subject = new Subject<Stock>();
    const eventSource = new EventSource(this.sseUrl);
    eventSource.onmessage = (event) => {
      this.ngZone.run(() => {
        subject.next(JSON.parse(event.data));
      });
    };
    eventSource.onerror = (error) => {
      subject.error(error);
      eventSource.close();
    };
    return subject.asObservable();
  }
}
