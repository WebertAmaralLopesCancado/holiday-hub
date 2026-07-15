import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';

export interface ConfirmDialogData { holidayName: string; }

@Component({
  selector: 'app-confirm-dialog',
  imports: [MatDialogModule, MatButtonModule, MatIconModule],
  template: `
    <h2 mat-dialog-title><span class="warning-icon"><mat-icon>warning</mat-icon></span>Excluir feriado</h2>
    <mat-dialog-content><p>Tem certeza de que deseja excluir <strong>{{ data.holidayName }}</strong>?</p><p class="warning-copy">Esta ação não poderá ser desfeita.</p></mat-dialog-content>
    <mat-dialog-actions align="end"><button mat-button type="button" (click)="cancel()">Cancelar</button><button mat-flat-button class="danger-button" type="button" [attr.aria-label]="'Confirmar exclusão de ' + data.holidayName" (click)="confirm()"><mat-icon>delete</mat-icon>Excluir</button></mat-dialog-actions>
  `,
  styles: `
    [mat-dialog-title] { display: flex; align-items: center; gap: 12px; padding-top: 24px; }
    .warning-icon { width: 40px; height: 40px; display: grid; place-items: center; border-radius: 50%; color: var(--app-danger); background: var(--app-danger-soft); }
    mat-dialog-content { width: min(430px, calc(100vw - 48px)); max-width: 100%; color: var(--app-text-muted); }
    mat-dialog-content p { margin: 0 0 8px; } mat-dialog-content strong { color: var(--app-text-strong); } .warning-copy { font-size: .875rem; }
    mat-dialog-actions { padding: 12px 24px 20px; gap: 8px; } .danger-button { --mat-button-filled-container-color: var(--app-danger); --mat-button-filled-label-text-color: white; }
    @media (max-width: 599px) { mat-dialog-content { width: auto; } mat-dialog-actions button { flex: 1; } }
  `,
})
export class ConfirmDialogComponent {
  readonly data = inject<ConfirmDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<ConfirmDialogComponent, boolean>);
  confirm(): void { this.dialogRef.close(true); }
  cancel(): void { this.dialogRef.close(false); }
}
