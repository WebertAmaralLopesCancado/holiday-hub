import { Component } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, MatIconModule, MatToolbarModule],
  template: `
    <mat-toolbar class="app-toolbar">
      <div class="toolbar-content">
        <div class="brand-icon" aria-hidden="true"><mat-icon>calendar_month</mat-icon></div>
        <div class="brand-copy"><span class="brand-name">HolidayHub</span><span class="brand-context">Gestão de feriados</span></div>
      </div>
    </mat-toolbar>
    <router-outlet />
  `,
  styles: `
    .app-toolbar { position: sticky; top: 0; z-index: 20; min-height: 72px; background: var(--app-primary); color: white; box-shadow: var(--app-shadow-sm); }
    .toolbar-content { width: min(100% - 32px, var(--app-max-width)); margin: 0 auto; display: flex; align-items: center; gap: 14px; }
    .brand-icon { width: 42px; height: 42px; display: grid; place-items: center; border-radius: 12px; background: rgba(255,255,255,.14); }
    .brand-icon mat-icon { width: 26px; height: 26px; font-size: 26px; }
    .brand-copy { display: flex; flex-direction: column; line-height: 1.15; }
    .brand-name { font: var(--mat-sys-title-large); font-weight: 600; letter-spacing: -.02em; }
    .brand-context { margin-top: 3px; font: var(--mat-sys-body-small); color: rgba(255,255,255,.78); }
    @media (max-width: 599px) { .app-toolbar { min-height: 64px; } .toolbar-content { width: calc(100% - 24px); } .brand-context { display: none; } }
  `,
})
export class App {}
