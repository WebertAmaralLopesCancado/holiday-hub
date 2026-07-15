import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import {
  Holiday,
  HolidayApiService,
  PagedHolidayResponse,
  UpdateHolidayRequest,
} from './holiday-api.service';

describe('HolidayApiService', () => {
  let service: HolidayApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [HolidayApiService, provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(HolidayApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('requests and maps a paged collection without absent optional filters', () => {
    const response: PagedHolidayResponse = {
      items: [holiday],
      totalCount: 6,
      page: 2,
      pageSize: 5,
    };
    let actual: PagedHolidayResponse | undefined;

    service.getPaged({ page: 2, pageSize: 5 }).subscribe((value) => (actual = value));

    const request = http.expectOne(
      (candidate) => candidate.url === '/api/holidays' && candidate.params.get('page') === '2',
    );
    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('pageSize')).toBe('5');
    expect(request.request.params.has('name')).toBe(false);
    expect(request.request.params.has('date')).toBe(false);
    request.flush(response);
    expect(actual).toEqual(response);
  });

  it('includes supplied name and civil-date filters', () => {
    service
      .getPaged({ page: 1, pageSize: 5, name: 'natal', date: '2026-12-25' })
      .subscribe();

    const request = http.expectOne('/api/holidays?page=1&pageSize=5&name=natal&date=2026-12-25');
    expect(request.request.method).toBe('GET');
    request.flush({ items: [], totalCount: 0, page: 1, pageSize: 5 });
  });

  it('updates a holiday using the route id and request contract', () => {
    const update: UpdateHolidayRequest = {
      name: 'Natal atualizado',
      date: '2026-12-25',
      description: null,
      legislation: 'Lei federal',
      type: 'Nacional',
    };
    let actual: Holiday | undefined;

    service.update(1, update).subscribe((value) => (actual = value));

    const request = http.expectOne('/api/holidays/1');
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(update);
    expect(request.request.body.id).toBeUndefined();
    expect(request.request.body.isManuallyModified).toBeUndefined();
    request.flush({ ...holiday, ...update, isManuallyModified: true });
    expect(actual?.date).toBe('2026-12-25');
  });

  it('deletes a holiday without expecting a response body', () => {
    let completed = false;

    service.delete(1).subscribe({ complete: () => (completed = true) });

    const request = http.expectOne('/api/holidays/1');
    expect(request.request.method).toBe('DELETE');
    expect(request.request.body).toBeNull();
    request.flush(null, { status: 204, statusText: 'No Content' });
    expect(completed).toBe(true);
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
