import { Component, OnInit, inject, signal } from '@angular/core';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTableModule } from '@angular/material/table';
import { Holiday, HolidayApiService } from './holiday-api.service';

@Component({
  selector: 'app-holiday-list',
  imports: [MatTableModule, MatPaginatorModule],
  templateUrl: './holiday-list.component.html',
})
export class HolidayListComponent implements OnInit {
  private static readonly pageSize = 5;
  private readonly holidayApi = inject(HolidayApiService);

  readonly displayedColumns = ['date', 'name', 'type'];
  readonly items = signal<Holiday[]>([]);
  readonly totalCount = signal(0);
  readonly pageIndex = signal(0);

  ngOnInit(): void {
    this.loadPage(0);
  }

  pageChanged(event: PageEvent): void {
    this.loadPage(event.pageIndex);
  }

  formatCivilDate(value: string): string {
    const [year, month, day] = value.split('-');
    return `${day}/${month}/${year}`;
  }

  private loadPage(pageIndex: number): void {
    this.holidayApi
      .getPaged({ page: pageIndex + 1, pageSize: HolidayListComponent.pageSize })
      .subscribe((result) => {
        this.items.set(result.items);
        this.totalCount.set(result.totalCount);
        this.pageIndex.set(pageIndex);
      });
  }
}
