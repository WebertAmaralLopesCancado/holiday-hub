import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { MatDialog } from '@angular/material/dialog';
import { of, Subject, throwError } from 'rxjs';
import { HolidayApiService, PagedHolidayResponse } from './holiday-api.service';
import { HolidayListComponent } from './holiday-list.component';

describe('HolidayListComponent grid and pagination', () => {
  let fixture: ComponentFixture<HolidayListComponent>;
  let api: { getPaged: ReturnType<typeof vi.fn>; delete: ReturnType<typeof vi.fn> };
  let dialog: { open: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    api = { getPaged: vi.fn().mockReturnValue(of(firstPage)), delete: vi.fn() };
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

  it('presents the page, filters and actions with accessible Portuguese labels', () => {
    expect(fixture.nativeElement.textContent).toContain('Gestão de feriados');
    expect(fixture.nativeElement.textContent).toContain('Feriados nacionais');
    expect(fixture.debugElement.query(By.css('[aria-label="Nome do feriado"]'))).not.toBeNull();
    expect(fixture.debugElement.query(By.css('[aria-label="Data do feriado"]'))).not.toBeNull();
    expect(fixture.nativeElement.querySelector('button[type="submit"]').textContent).toContain('Buscar');
    expect(fixture.nativeElement.querySelector('[aria-label="Limpar filtros"]')).not.toBeNull();
    expect(fixture.nativeElement.querySelector('[aria-label="Editar feriado Natal 1"]')).not.toBeNull();
    expect(fixture.nativeElement.querySelector('[aria-label="Excluir feriado Natal 1"]')).not.toBeNull();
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

    fixture.debugElement.query(By.css('[aria-label="Editar feriado Natal 1"]')).nativeElement.click();
    fixture.detectChanges();

    expect(dialog.open).toHaveBeenCalledWith(expect.anything(), { data: firstPage.items[0] });
    expect(fixture.nativeElement.textContent).toContain('Natal atualizado');
  });

  it('resets to page one and sends the name filter when it changes', () => {
    const paginator = fixture.debugElement.query(By.css('mat-paginator'));
    paginator.componentInstance.page.emit({ pageIndex: 1, pageSize: 5, length: 12 });
    fixture.detectChanges();
    const input: HTMLInputElement = fixture.debugElement.query(By.css('[aria-label="Nome do feriado"]')).nativeElement;

    input.value = 'natal';
    input.dispatchEvent(new Event('change'));
    fixture.detectChanges();

    expect(api.getPaged).toHaveBeenLastCalledWith({ page: 1, pageSize: 5, name: 'natal' });
    expect(paginator.componentInstance.pageIndex).toBe(0);
  });

  it('sends name and civil-date filters together without local filtering', () => {
    const name: HTMLInputElement = fixture.debugElement.query(By.css('[aria-label="Nome do feriado"]')).nativeElement;
    const date: HTMLInputElement = fixture.debugElement.query(By.css('[aria-label="Data do feriado"]')).nativeElement;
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

  it('clears both filters and returns to the first server-side page', () => {
    fixture.componentInstance.nameChanged('Natal');
    fixture.componentInstance.dateChanged('2026-12-25');

    fixture.nativeElement.querySelector('[aria-label="Limpar filtros"]').click();
    fixture.detectChanges();

    expect(fixture.componentInstance.nameFilter()).toBe('');
    expect(fixture.componentInstance.dateFilter()).toBe('');
    expect(api.getPaged).toHaveBeenLastCalledWith({ page: 1, pageSize: 5 });
  });

  it('shows loading while a list request is pending and hides it on success', () => {
    const pending = new Subject<PagedHolidayResponse>();
    api.getPaged.mockReturnValue(pending);

    fixture.componentInstance.pageChanged({ pageIndex: 1, pageSize: 5, length: 12 });
    fixture.detectChanges();
    expect(fixture.debugElement.query(By.css('[role="progressbar"]'))).not.toBeNull();

    pending.next({ ...firstPage, page: 2 });
    pending.complete();
    fixture.detectChanges();
    expect(fixture.debugElement.query(By.css('[role="progressbar"]'))).toBeNull();
  });

  it('shows an explicit empty state when the successful page has no items', () => {
    api.getPaged.mockReturnValue(of({ items: [], totalCount: 0, page: 1, pageSize: 5 }));

    fixture.componentInstance.pageChanged({ pageIndex: 0, pageSize: 5, length: 0 });
    fixture.detectChanges();

    expect(fixture.debugElement.query(By.css('[data-state="empty"]')).nativeElement.textContent).toContain(
      'Nenhum feriado encontrado',
    );
  });

  it('shows an error, ends loading and preserves previously loaded items', () => {
    api.getPaged.mockReturnValue(throwError(() => new Error('technical detail')));

    fixture.componentInstance.pageChanged({ pageIndex: 1, pageSize: 5, length: 12 });
    fixture.detectChanges();

    expect(fixture.debugElement.query(By.css('[role="alert"]')).nativeElement.textContent).toContain(
      'Não foi possível carregar os feriados',
    );
    expect(fixture.debugElement.query(By.css('[role="progressbar"]'))).toBeNull();
    expect(fixture.nativeElement.textContent).toContain('Natal 1');
    expect(fixture.nativeElement.textContent).not.toContain('technical detail');
  });

  it('does not delete or mutate the grid when confirmation is cancelled', () => {
    dialog.open.mockReturnValue({ afterClosed: () => of(false) });

    fixture.debugElement.query(By.css('[aria-label="Excluir feriado Natal 1"]')).nativeElement.click();
    fixture.detectChanges();

    expect(api.delete).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Natal 1');
  });

  it('deletes the selected holiday after confirmation and removes its row on success', () => {
    dialog.open.mockReturnValue({ afterClosed: () => of(true) });
    api.delete.mockReturnValue(of(undefined));

    fixture.debugElement.query(By.css('[aria-label="Excluir feriado Natal 1"]')).nativeElement.click();
    fixture.detectChanges();

    expect(api.delete).toHaveBeenCalledWith(1);
    expect(fixture.nativeElement.textContent).not.toContain('Natal 1');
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
