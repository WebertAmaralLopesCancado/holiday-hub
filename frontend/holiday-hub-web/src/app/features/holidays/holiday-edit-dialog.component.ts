import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Holiday, HolidayApiService, UpdateHolidayRequest } from './holiday-api.service';

@Component({
  selector: 'app-holiday-edit-dialog',
  imports: [ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>Editar feriado</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field><mat-label>Nome</mat-label><input matInput formControlName="name" /></mat-form-field>
        <mat-form-field><mat-label>Data</mat-label><input matInput formControlName="date" /></mat-form-field>
        <mat-form-field><mat-label>Descrição</mat-label><input matInput formControlName="description" /></mat-form-field>
        <mat-form-field><mat-label>Legislação</mat-label><input matInput formControlName="legislation" /></mat-form-field>
        <mat-form-field><mat-label>Tipo</mat-label><input matInput formControlName="type" /></mat-form-field>
      </form>
      @if (errorMessage()) {
        <p role="alert">{{ errorMessage() }}</p>
      }
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button type="button" (click)="cancel()">Cancelar</button>
      <button mat-flat-button type="button" [disabled]="form.invalid" (click)="save()">Salvar</button>
    </mat-dialog-actions>
  `,
})
export class HolidayEditDialogComponent {
  private readonly holiday = inject<Holiday>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<HolidayEditDialogComponent, Holiday | undefined>);
  private readonly holidayApi = inject(HolidayApiService);

  readonly errorMessage = signal<string | null>(null);
  readonly form = new FormGroup({
    name: new FormControl(this.holiday.name, { nonNullable: true, validators: Validators.required }),
    date: new FormControl(toDisplayDate(this.holiday.date), {
      nonNullable: true,
      validators: Validators.required,
    }),
    description: new FormControl(this.holiday.description),
    legislation: new FormControl(this.holiday.legislation),
    type: new FormControl(this.holiday.type),
  });

  save(): void {
    if (this.form.invalid) {
      return;
    }

    const value = this.form.getRawValue();
    const request: UpdateHolidayRequest = {
      ...value,
      date: toApiDate(value.date),
    };

    this.holidayApi.update(this.holiday.id, request).subscribe({
      next: (updated) => this.dialogRef.close(updated),
      error: () => this.errorMessage.set('Não foi possível atualizar o feriado.'),
    });
  }

  cancel(): void {
    this.dialogRef.close();
  }
}

function toDisplayDate(value: string): string {
  const [year, month, day] = value.split('-');
  return `${day}/${month}/${year}`;
}

function toApiDate(value: string): string {
  const [day, month, year] = value.split('/');
  return `${year}-${month}-${day}`;
}
