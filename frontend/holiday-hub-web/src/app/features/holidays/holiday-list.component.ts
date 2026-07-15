import { Component, OnInit, inject, signal } from '@angular/core';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatTableModule } from '@angular/material/table';
import { Holiday, HolidayApiService } from './holiday-api.service';
import { HolidayEditDialogComponent } from './holiday-edit-dialog.component';

@Component({
  selector: 'app-holiday-list',
  imports: [MatTableModule, MatPaginatorModule, MatButtonModule],
  templateUrl: './holiday-list.component.html',
})
export class HolidayListComponent implements OnInit {
  private static readonly pageSize = 5;
  private readonly holidayApi = inject(HolidayApiService);
  private readonly dialog = inject(MatDialog);

  readonly displayedColumns = ['date', 'name', 'type', 'actions'];
  readonly items = signal<Holiday[]>([]);
  readonly totalCount = signal(0);
  readonly pageIndex = signal(0);
  readonly nameFilter = signal('');
  readonly dateFilter = signal('');

  ngOnInit(): void {
    this.loadPage(0);
  }

  pageChanged(event: PageEvent): void {
    this.loadPage(event.pageIndex);
  }

  nameChanged(value: string): void {
    this.nameFilter.set(value);
    this.loadPage(0);
  }

  dateChanged(value: string): void {
    this.dateFilter.set(value);
    this.loadPage(0);
  }

  edit(holiday: Holiday): void {
    this.dialog
      .open(HolidayEditDialogComponent, { data: holiday })
      .afterClosed()
      .subscribe((updated) => {
        if (updated) {
          this.items.update((items) => items.map((item) => (item.id === updated.id ? updated : item)));
        }
      });
  }

  formatCivilDate(value: string): string {
    const [year, month, day] = value.split('-');
    return `${day}/${month}/${year}`;
  }

  private loadPage(pageIndex: number): void {
    const name = this.nameFilter();
    const date = this.dateFilter();
    this.holidayApi
      .getPaged({
        page: pageIndex + 1,
        pageSize: HolidayListComponent.pageSize,
        ...(name ? { name } : {}),
        ...(date ? { date } : {}),
      })
      .subscribe((result) => {
        this.items.set(result.items);
        this.totalCount.set(result.totalCount);
        this.pageIndex.set(pageIndex);
      });
  }
}
