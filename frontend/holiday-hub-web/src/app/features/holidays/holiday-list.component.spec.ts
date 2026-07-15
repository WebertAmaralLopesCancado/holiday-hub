import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from '../../app.routes';
import { HolidayListComponent } from './holiday-list.component';

describe('HolidayListComponent route', () => {
  it('renders the placeholder when /holidays is activated', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter(routes)] });
    const harness = await RouterTestingHarness.create();

    await harness.navigateByUrl('/holidays', HolidayListComponent);

    expect(harness.routeNativeElement?.textContent).toContain('Holiday management');
  });
});
