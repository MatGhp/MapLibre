import { Injectable, inject } from '@angular/core';
import {
  BehaviorSubject,
  Observable,
  catchError,
  combineLatest,
  debounceTime,
  distinctUntilChanged,
  finalize,
  map,
  of,
  shareReplay,
  switchMap,
} from 'rxjs';
import { Field, FieldQuery } from '../models/field.model';
import { FieldsApiService } from './fields-api.service';

/**
 * Lightweight RxJS-based state layer — no Redux overhead for this demo scope.
 *
 * Architecture decision: BehaviorSubjects for filter state + combineLatest pipeline
 * keeps the data flow declarative and easy to explain in interviews.
 */
@Injectable({ providedIn: 'root' })
export class FieldMapStateService {
  private readonly api = inject(FieldsApiService);

  // --- filter sources ---
  private readonly search$ = new BehaviorSubject<string>('');
  private readonly cropType$ = new BehaviorSubject<string>('');
  private readonly status$ = new BehaviorSubject<string>('');

  // --- loading / error signals ---
  private readonly loadingSubject = new BehaviorSubject<boolean>(false);
  private readonly errorSubject = new BehaviorSubject<string | null>(null);

  readonly loading$: Observable<boolean> = this.loadingSubject.asObservable();
  readonly error$: Observable<string | null> = this.errorSubject.asObservable();

  /**
   * Reactive fields stream.
   * combineLatest keeps all three filters in sync; debounce avoids rapid API calls;
   * switchMap cancels in-flight requests when filters change.
   */
  readonly fields$: Observable<Field[]> = combineLatest([
    this.search$.pipe(debounceTime(300), distinctUntilChanged()),
    this.cropType$.pipe(distinctUntilChanged()),
    this.status$.pipe(distinctUntilChanged()),
  ]).pipe(
    switchMap(([search, cropType, status]) => {
      const query: FieldQuery = {};
      if (search)   query.search = search;
      if (cropType) query.cropType = cropType;
      if (status)   query.status = status;

      this.loadingSubject.next(true);
      this.errorSubject.next(null);

      return this.api.getFields(query).pipe(
        catchError((err) => {
          this.errorSubject.next(err?.message ?? 'Failed to load fields.');
          return of<Field[]>([]);
        }),
        finalize(() => this.loadingSubject.next(false)),
      );
    }),
    shareReplay(1),
  );

  // --- public filter setters ---
  setSearch(value: string): void  { this.search$.next(value); }
  setCropType(value: string): void { this.cropType$.next(value); }
  setStatus(value: string): void  { this.status$.next(value); }
  resetFilters(): void {
    this.search$.next('');
    this.cropType$.next('');
    this.status$.next('');
  }
}
