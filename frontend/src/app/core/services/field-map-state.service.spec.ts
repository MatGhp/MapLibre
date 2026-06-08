import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { vi, beforeEach, afterEach, describe, it, expect } from 'vitest';
import { FieldMapStateService } from './field-map-state.service';
import { Field } from '../models/field.model';

const mockFields: Field[] = [
  { id: 1, name: 'Sonnenfeld', cropType: 'Corn', status: 'Active', latitude: 48.45, longitude: 11.07, areaInHectares: 10, lastUpdated: '2024-06-01' },
  { id: 2, name: 'Weizenacker', cropType: 'Wheat', status: 'Harvested', latitude: 48.50, longitude: 11.10, areaInHectares: 8, lastUpdated: '2024-05-20' },
];

/**
 * State service tests — validates the RxJS pipeline: debounce, combineLatest, switchMap.
 * Uses Vitest fake timers to control RxJS debounceTime without zone.js dependency.
 */
describe('FieldMapStateService', () => {
  let service: FieldMapStateService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    vi.useFakeTimers();

    TestBed.configureTestingModule({
      providers: [
        FieldMapStateService,
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    service = TestBed.inject(FieldMapStateService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    vi.useRealTimers();
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should expose loading$ and error$ observables', () => {
    expect(service.loading$).toBeDefined();
    expect(service.error$).toBeDefined();
  });

  it('should emit initial loading=false', () => {
    let loadingValue: boolean | undefined;
    service.loading$.subscribe((v) => (loadingValue = v));
    expect(loadingValue).toBe(false);
  });

  it('should emit initial error=null', () => {
    let errorValue: string | null | undefined;
    service.error$.subscribe((e) => (errorValue = e));
    expect(errorValue).toBeNull();
  });

  it('should fire an HTTP request after 300ms debounce on initial subscription', () => {
    service.fields$.subscribe();

    // Before debounce — no request should be pending
    expect(httpMock.match((r) => r.url.includes('/api/fields')).length).toBe(0);

    // Advance past the 300ms debounce on the search$ BehaviorSubject
    vi.advanceTimersByTime(350);

    const req = httpMock.expectOne((r) => r.url.includes('/api/fields'));
    expect(req.request.method).toBe('GET');
    req.flush(mockFields);
  });

  it('should debounce rapid search changes and only send one request', () => {
    service.fields$.subscribe();
    vi.advanceTimersByTime(350);
    httpMock.expectOne((r) => r.url.includes('/api/fields')).flush([]);

    // Rapid-fire — only the last search value should reach the API
    service.setSearch('c');
    service.setSearch('co');
    service.setSearch('cor');
    service.setSearch('corn');
    vi.advanceTimersByTime(350);

    const req = httpMock.expectOne(
      (r) => r.url.includes('/api/fields') && r.params.get('search') === 'corn'
    );
    expect(req).toBeTruthy();
    req.flush(mockFields);
  });

  it('should emit fields returned by the API', () => {
    const received: Field[][] = [];
    service.fields$.subscribe((f) => received.push(f));

    vi.advanceTimersByTime(350);
    httpMock.expectOne((r) => r.url.includes('/api/fields')).flush(mockFields);

    expect(received).toEqual(expect.arrayContaining([[...mockFields]]));
  });

  it('should set error$ and return empty array on HTTP error', () => {
    let error: string | null = null;
    let fields: Field[] = [{ id: 99 } as Field]; // non-empty sentinel

    service.error$.subscribe((e) => (error = e));
    service.fields$.subscribe((f) => (fields = f));

    vi.advanceTimersByTime(350);
    httpMock.expectOne((r) => r.url.includes('/api/fields')).error(new ErrorEvent('network error'));

    expect(error).not.toBeNull();
    expect(fields).toEqual([]);
  });

  it('should send a request without params after resetFilters()', () => {
    service.fields$.subscribe();
    vi.advanceTimersByTime(350);
    // Flush initial no-filter request
    httpMock.expectOne((r) => r.url.includes('/api/fields')).flush([]);

    // Apply a search filter so the next state change is meaningful
    service.setSearch('corn');
    vi.advanceTimersByTime(350);
    httpMock.expectOne((r) => r.url.includes('/api/fields')).flush(mockFields);

    // Reset → search changes from 'corn' → '' → triggers new debounced request
    service.resetFilters();
    vi.advanceTimersByTime(350);

    const req = httpMock.expectOne((r) => r.url.includes('/api/fields'));
    expect(req.request.params.keys().length).toBe(0);
    req.flush([]);
  });
});

