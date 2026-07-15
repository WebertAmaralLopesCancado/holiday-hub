import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { Holiday, HolidayApiService, UpdateHolidayRequest } from './holiday-api.service';

@Component({
  selector: 'app-holiday-edit-dialog',
  imports: [ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule],
  template: `
    <h2 mat-dialog-title><mat-icon aria-hidden="true">edit_calendar</mat-icon><span>Editar feriado</span></h2>
    <mat-dialog-content class="dialog-content">
      <p class="dialog-intro">Atualize as informações de <strong>{{ holiday.name }}</strong>.</p>
      <form [formGroup]="form" class="edit-form">
        <mat-form-field appearance="outline" class="full-width"><mat-label>Nome</mat-label><input matInput formControlName="name" /></mat-form-field>
        <div class="form-row">
          <mat-form-field appearance="outline"><mat-label>Data</mat-label><input matInput formControlName="date" inputmode="numeric" /></mat-form-field>
          <mat-form-field appearance="outline"><mat-label>Tipo</mat-label><input matInput formControlName="type" /></mat-form-field>
        </div>
        <mat-form-field appearance="outline" class="full-width"><mat-label>Descrição</mat-label><textarea matInput rows="3" formControlName="description"></textarea></mat-form-field>
        <mat-form-field appearance="outline" class="full-width"><mat-label>Legislação</mat-label><textarea matInput rows="2" formControlName="legislation"></textarea></mat-form-field>
      </form>
      @if (errorMessage()) { <div class="dialog-error" role="alert"><mat-icon>error_outline</mat-icon>{{ errorMessage() }}</div> }
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button type="button" (click)="cancel()">Cancelar</button>
      <button mat-flat-button type="button" [disabled]="form.invalid" (click)="save()"><mat-icon>save</mat-icon>Salvar alterações</button>
    </mat-dialog-actions>
  `,
  styles: `
    [mat-dialog-title] { display: flex; align-items: center; gap: 12px; padding-top: 24px; color: var(--app-text-strong); }
    [mat-dialog-title] mat-icon { color: var(--app-primary); }
    .dialog-content { width: min(620px, calc(100vw - 48px)); max-width: 100%; padding-top: 4px; }
    .dialog-intro { margin: 0 0 20px; color: var(--app-text-muted); }
    .edit-form { display: grid; gap: 4px; } .full-width { width: 100%; }
    .form-row { display: grid; grid-template-columns: 1fr 1fr; gap: 16px; } .form-row mat-form-field { width: 100%; }
    .dialog-error { display: flex; align-items: center; gap: 8px; margin-bottom: 8px; padding: 12px; border-radius: 10px; color: var(--app-danger); background: var(--app-danger-soft); }
    mat-dialog-actions { padding: 12px 24px 20px; gap: 8px; }
    @media (max-width: 599px) { .dialog-content { width: auto; } .form-row { grid-template-columns: 1fr; gap: 4px; } mat-dialog-actions button { flex: 1; } }
  `,
})
export class HolidayEditDialogComponent {
  readonly holiday = inject<Holiday>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<HolidayEditDialogComponent, Holiday | undefined>);
  private readonly holidayApi = inject(HolidayApiService);
  readonly errorMessage = signal<string | null>(null);
  readonly form = new FormGroup({
    name: new FormControl(this.holiday.name, { nonNullable: true, validators: Validators.required }),
    date: new FormControl(toDisplayDate(this.holiday.date), { nonNullable: true, validators: Validators.required }),
    description: new FormControl(this.holiday.description), legislation: new FormControl(this.holiday.legislation), type: new FormControl(this.holiday.type),
  });

  save(): void {
    if (this.form.invalid) return;
    const value = this.form.getRawValue();
    const request: UpdateHolidayRequest = { ...value, date: toApiDate(value.date) };
    this.holidayApi.update(this.holiday.id, request).subscribe({ next: (updated) => this.dialogRef.close(updated), error: () => this.errorMessage.set('Não foi possível atualizar o feriado.') });
  }
  cancel(): void { this.dialogRef.close(); }
}

function toDisplayDate(value: string): string { const [year, month, day] = value.split('-'); return `${day}/${month}/${year}`; }
function toApiDate(value: string): string { const [day, month, year] = value.split('/'); return `${year}-${month}-${day}`; }
