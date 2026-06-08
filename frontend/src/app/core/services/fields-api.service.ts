import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Field, FieldQuery } from '../models/field.model';

/**
 * Isolated API client — the only place that knows about the backend URL and HTTP shape.
 * Kept intentionally thin: no error handling, no state — that lives in FieldMapStateService.
 */
@Injectable({ providedIn: 'root' })
export class FieldsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5139/api/fields';

  getFields(query: FieldQuery = {}): Observable<Field[]> {
    let params = new HttpParams();

    if (query.search)   params = params.set('search', query.search);
    if (query.cropType) params = params.set('cropType', query.cropType);
    if (query.status)   params = params.set('status', query.status);
    if (query.minLat != null) params = params.set('minLat', query.minLat);
    if (query.minLng != null) params = params.set('minLng', query.minLng);
    if (query.maxLat != null) params = params.set('maxLat', query.maxLat);
    if (query.maxLng != null) params = params.set('maxLng', query.maxLng);

    return this.http.get<Field[]>(this.baseUrl, { params });
  }
}
