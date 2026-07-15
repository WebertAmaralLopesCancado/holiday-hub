import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface Holiday {
  id: number;
  date: string;
  name: string;
  description: string | null;
  legislation: string | null;
  type: string | null;
  isManuallyModified: boolean;
}

export interface PagedHolidayResponse {
  items: Holiday[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface HolidayQuery {
  page: number;
  pageSize: number;
  name?: string;
  date?: string;
}

export interface UpdateHolidayRequest {
  name: string;
  date: string;
  description: string | null;
  legislation: string | null;
  type: string | null;
}

@Injectable({ providedIn: 'root' })
export class HolidayApiService {
  private readonly http = inject(HttpClient);
  private readonly holidaysUrl = '/api/holidays';

  getPaged(query: HolidayQuery): Observable<PagedHolidayResponse> {
    return this.http.get<PagedHolidayResponse>(this.holidaysUrl, {
      params: this.buildQueryParams(query),
    });
  }

  update(id: number, request: UpdateHolidayRequest): Observable<Holiday> {
    return this.http.put<Holiday>(`${this.holidaysUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.holidaysUrl}/${id}`);
  }

  private buildQueryParams(query: HolidayQuery): HttpParams {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize);

    const name = query.name?.trim();
    if (name) {
      params = params.set('name', name);
    }

    if (query.date) {
      params = params.set('date', query.date);
    }

    return params;
  }
}
