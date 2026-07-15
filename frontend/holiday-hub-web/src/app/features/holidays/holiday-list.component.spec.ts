import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { MatDialog } from '@angular/material/dialog';
import { of } from 'rxjs';
import { HolidayApiService, PagedHolidayResponse } from './holiday-api.service';
import { HolidayListComponent } from './holiday-list.component';

describe('HolidayListComponent grid and pagination', () => {
  let fixture: ComponentFixture<HolidayListComponent>;
  let api: { getPaged: ReturnType<typeof vi.fn> };
  let dialog: { open: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    api = { getPaged: vi.fn().mockReturnValue(of(firstPage)) };
    dialog = { open: vi.fn().mockReturnValue({ afterClosed: () => of(undefined) }) };

    await TestBed.configureTestingModule({
      imports: [HolidayListComponent],
      providers: [
        { provide: HolidayApiService, useValue: api },
        { provide: MatDialog, useValue: dialog },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(HolidayListComponent);
    fixture.detectChanges();
  });

  it('loads page one and renders exactly five server-provided rows', () => {
    expect(api.getPaged).toHaveBeenCalledWith({ page: 1, pageSize: 5 });
    expect(fixture.debugElement.queryAll(By.css('tbody tr'))).toHaveLength(5);
    expect(fixture.nativeElement.textContent).toContain('25/12/2026');
    expect(fixture.nativeElement.textContent).toContain('Natal 5');

    const paginator = fixture.debugElement.query(By.css('mat-paginator'));
    expect(paginator.componentInstance.length).toBe(12);
    expect(paginator.componentInstance.pageSize).toBe(5);
    expect(paginator.componentInstance.pageIndex).toBe(0);
  });

  it('requests the corresponding one-based backend page when pagination changes', () => {
    api.getPaged.mockReturnValue(of({ ...firstPage, page: 2 }));
    const paginator = fixture.debugElement.query(By.css('mat-paginator'));

    paginator.componentInstance.page.emit({ pageIndex: 1, pageSize: 5, length: 12 });
    fixture.detectChanges();

    expect(api.getPaged).toHaveBeenLastCalledWith({ page: 2, pageSize: 5 });
  });

  it('opens the edit dialog with the selected holiday and reflects its result', () => {
    const updated = { ...firstPage.items[0], name: 'Natal atualizado' };
    dialog.open.mockReturnValue({ afterClosed: () => of(updated) });

    fixture.debugElement.query(By.css('[aria-label="Editar Natal 1"]')).nativeElement.click();
    fixture.detectChanges();

    expect(dialog.open).toHaveBeenCalledWith(expect.anything(), { data: firstPage.items[0] });
    expect(fixture.nativeElement.textContent).toContain('Natal atualizado');
  });

  it('resets to page one and sends the name filter when it changes', () => {
    const paginator = fixture.debugElement.query(By.css('mat-paginator'));
    paginator.componentInstance.page.emit({ pageIndex: 1, pageSize: 5, length: 12 });
    fixture.detectChanges();
    const input: HTMLInputElement = fixture.debugElement.query(By.css('[aria-label="Filtrar por nome"]')).nativeElement;

    input.value = 'natal';
    input.dispatchEvent(new Event('change'));
    fixture.detectChanges();

    expect(api.getPaged).toHaveBeenLastCalledWith({ page: 1, pageSize: 5, name: 'natal' });
    expect(paginator.componentInstance.pageIndex).toBe(0);
  });

  it('sends name and civil-date filters together without local filtering', () => {
    const name: HTMLInputElement = fixture.debugElement.query(By.css('[aria-label="Filtrar por nome"]')).nativeElement;
    const date: HTMLInputElement = fixture.debugElement.query(By.css('[aria-label="Filtrar por data"]')).nativeElement;
    name.value = 'Natal';
    name.dispatchEvent(new Event('change'));
    date.value = '2026-12-25';
    date.dispatchEvent(new Event('change'));

    expect(api.getPaged).toHaveBeenLastCalledWith({
      page: 1,
      pageSize: 5,
      name: 'Natal',
      date: '2026-12-25',
    });
  });
});

const firstPage: PagedHolidayResponse = {
  items: Array.from({ length: 5 }, (_, index) => ({
    id: index + 1,
    date: '2026-12-25',
    name: `Natal ${index + 1}`,
    description: null,
    legislation: null,
    type: 'Nacional',
    isManuallyModified: false,
  })),
  totalCount: 12,
  page: 1,
  pageSize: 5,
};
