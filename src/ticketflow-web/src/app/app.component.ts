import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

interface RuntimeConfig {
  environment: string;
  apiBaseUrl: string;
}

interface EventDto {
  id: number;
  title: string;
  category: string;
  price: number;
  flashDiscountActive: boolean;
  finalPrice: number;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div style="max-width: 760px; margin: 0 auto;">
      <h1>TicketFlow <span style="font-size: 0.9rem; padding: 4px 10px; border-radius: 6px; background: #1e293b;">{{ config.environment }}</span></h1>

      <div *ngIf="flashDiscountsEnabled" style="background: #f59e0b; color: #111827; padding: 12px 16px; border-radius: 8px; margin: 16px 0; font-weight: 600;">
        FLASH DISCOUNTS ACTIVE — 20% OFF ALL TICKETS!
      </div>

      <p style="color: #94a3b8;">Backend Version: <strong>{{ versionInfo }}</strong></p>

      <div *ngFor="let ev of events" style="background: #1e293b; padding: 14px; border-radius: 8px; margin-bottom: 10px;">
        <div style="font-size: 1.1rem; font-weight: 600;">{{ ev.title }}</div>
        <div style="color: #94a3b8; font-size: 0.9rem;">Category: {{ ev.category }}</div>
        <div style="margin-top: 6px;">
          Price: <strong>\${{ ev.finalPrice }}</strong>
          <span *ngIf="ev.flashDiscountActive" style="text-decoration: line-through; color: #94a3b8; margin-left: 8px;">\${{ ev.price }}</span>
        </div>
      </div>
    </div>
  `
})
export class AppComponent implements OnInit {
  private readonly http = inject(HttpClient);

  config: RuntimeConfig = { environment: 'LOCAL', apiBaseUrl: '' };
  events: EventDto[] = [];
  versionInfo = 'loading...';

  flashDiscountsEnabled = false;

  ngOnInit(): void {
    this.http.get<RuntimeConfig>('/assets/config.json').subscribe({
      next: cfg => {
        this.config = cfg;
        this.loadData();
      },
      error: () => this.loadData()
    });
  }

  private loadData(): void {
    const base = this.config.apiBaseUrl || '';
    this.http.get<any>(`${base}/api/version`).subscribe({
      next: v => (this.versionInfo = `${v.version} (${v.channel})`),
      error: () => (this.versionInfo = 'unreachable')
    });
    this.http.get<EventDto[]>(`${base}/api/events`).subscribe({
      next: data => (this.events = data)
    });
    this.http.get<{ flashDiscounts: boolean }>(`${base}/api/features`).subscribe({
      next: f => (this.flashDiscountsEnabled = Boolean(f.flashDiscounts)),
      error: () => (this.flashDiscountsEnabled = false)
    });
  }
}
