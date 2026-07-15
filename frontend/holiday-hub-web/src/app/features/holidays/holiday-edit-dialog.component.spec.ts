import { TestBed } from '@angular/core/testing';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { of } from 'rxjs';
import { Holiday, HolidayApiService } from './holiday-api.service';
import { HolidayEditDialogComponent } from './holiday-edit-dialog.component';

describe('HolidayEditDialogComponent', () => {
  let component: HolidayEditDialogComponent;
  let fixture: ReturnType<typeof TestBed.createComponent<HolidayEditDialogComponent>>;
  let api: { update: ReturnType<typeof vi.fn> };
  let dialogRef: { close: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    api = { update: vi.fn() };
    dialogRef = { close: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [HolidayEditDialogComponent],
      providers: [
        { provide: HolidayApiService, useValue: api },
        { provide: MatDialogRef, useValue: dialogRef },
        { provide: MAT_DIALOG_DATA, useValue: holiday },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(HolidayEditDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('renders an accessible Material edit form with Portuguese actions', () => {
    expect(fixture.nativeElement.querySelector('[mat-dialog-title]').textContent).toContain('Editar feriado');
    expect(fixture.nativeElement.querySelector('textarea[formcontrolname="description"]')).not.toBeNull();
    expect(fixture.nativeElement.textContent).toContain('Cancelar');
    expect(fixture.nativeElement.textContent).toContain('Salvar alterações');
  });

  it('initializes editable fields and presents the civil date as dd/MM/yyyy', () => {
    expect(component.form.getRawValue()).toEqual({
      name: 'Natal',
      date: '25/12/2026',
      description: null,
      legislation: null,
      type: 'Nacional',
    });
    expect(component.form.contains('id')).toBe(false);
    expect(component.form.contains('isManuallyModified')).toBe(false);
  });

  it('sends only the update contract and closes with the updated holiday', () => {
    const updated = { ...holiday, name: 'Natal atualizado', isManuallyModified: true };
    api.update.mockReturnValue(of(updated));
    component.form.patchValue({ name: 'Natal atualizado' });

    component.save();

    expect(api.update).toHaveBeenCalledWith(holiday.id, {
      name: 'Natal atualizado',
      date: '2026-12-25',
      description: null,
      legislation: null,
      type: 'Nacional',
    });
    expect(dialogRef.close).toHaveBeenCalledWith(updated);
  });

  it('closes without updating when cancelled', () => {
    component.cancel();

    expect(api.update).not.toHaveBeenCalled();
    expect(dialogRef.close).toHaveBeenCalledWith();
  });
});

const holiday: Holiday = {
  id: 1,
  date: '2026-12-25',
  name: 'Natal',
  description: null,
  legislation: null,
  type: 'Nacional',
  isManuallyModified: false,
};
