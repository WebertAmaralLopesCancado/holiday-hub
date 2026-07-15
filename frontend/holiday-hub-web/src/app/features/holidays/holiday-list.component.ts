import { Component, OnInit, inject, signal } from '@angular/core';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Holiday, HolidayApiService } from './holiday-api.service';
import { HolidayEditDialogComponent } from './holiday-edit-dialog.component';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog.component';

@Component({
  selector: 'app-holiday-list',
  imports: [MatTableModule, MatPaginatorModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatIconModule, MatInputModule, MatProgressBarModule, MatTooltipModule],
  templateUrl: './holiday-list.component.html',
  styleUrl: './holiday-list.component.scss',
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
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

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

  applyFilters(): void { this.loadPage(0); }

  clearFilters(): void {
    this.nameFilter.set('');
    this.dateFilter.set('');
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

  deleteHoliday(holiday: Holiday): void {
    this.dialog
      .open(ConfirmDialogComponent, { data: { holidayName: holiday.name } })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) {
          return;
        }

        this.holidayApi.delete(holiday.id).subscribe({
          next: () => {
            this.items.update((items) => items.filter((item) => item.id !== holiday.id));
            this.totalCount.update((count) => Math.max(0, count - 1));
          },
          error: () => this.error.set('Não foi possível excluir o feriado.'),
        });
      });
  }

  formatCivilDate(value: string): string {
    const [year, month, day] = value.split('-');
    return `${day}/${month}/${year}`;
  }

  private loadPage(pageIndex: number): void {
    this.loading.set(true);
    this.error.set(null);
    const name = this.nameFilter();
    const date = this.dateFilter();
    this.holidayApi
      .getPaged({
        page: pageIndex + 1,
        pageSize: HolidayListComponent.pageSize,
        ...(name ? { name } : {}),
        ...(date ? { date } : {}),
      })
      .subscribe({
        next: (result) => {
          this.items.set(result.items);
          this.totalCount.set(result.totalCount);
          this.pageIndex.set(pageIndex);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Não foi possível carregar os feriados.');
          this.loading.set(false);
        },
      });
  }
}
