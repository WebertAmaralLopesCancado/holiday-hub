import { TestBed } from '@angular/core/testing';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('renders the HolidayHub Material toolbar in Portuguese', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    const toolbar = fixture.nativeElement.querySelector('mat-toolbar');
    expect(toolbar).not.toBeNull();
    expect(toolbar.textContent).toContain('HolidayHub');
    expect(toolbar.textContent).toContain('Gestão de feriados');
  });

});
