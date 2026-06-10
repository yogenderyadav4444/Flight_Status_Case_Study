import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    HttpClientModule
  ],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {

  flightNumber = '';
  date = '';

  loading = false;
  error = '';

  result: any = null;

  constructor(private http: HttpClient) {}

  searchFlight() {

    if (!this.flightNumber || !this.date) {
      this.error = 'Flight Number and Date are required';
      return;
    }

    this.loading = true;
    this.error = '';
    this.result = null;

    const parts = this.date.split('-');

    const formattedDate =
      `${parts[2]}/${parts[1]}/${parts[0]}`;

    const url =
      `https://localhost:58141/flights/status?flightNumber=${this.flightNumber}&date=${formattedDate}`;

    this.http.get(url).subscribe({
      next: (response: any) => {

        const statusMap: any = {
          0: 'OnTime',
          1: 'Delayed',
          2: 'Cancelled',
          3: 'Diverted',
          4: 'Unknown'
        };

        response.status =
          statusMap[response.status] || 'Unknown';

        this.result = response;

        this.loading = false;
      },
      error: (err) => {
        console.error(err);

        this.error =
          'Failed to fetch flight status';

        this.loading = false;
      }
    });
  }
}