import { TestBed, fakeAsync, tick } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { FieldsApiService } from './fields-api.service';
import { Field } from '../models/field.model';

describe('FieldsApiService', () => {
  let service: FieldsApiService;
  let httpMock: HttpTestingController;

  const mockFields: Field[] = [
    { id: 1, name: 'Sonnenfeld', cropType: 'Corn', status: 'Active', latitude: 48.45, longitude: 11.07, areaInHectares: 10, lastUpdated: '2024-06-01' },
    { id: 2, name: 'Weizenacker', cropType: 'Wheat', status: 'Harvested', latitude: 48.50, longitude: 11.10, areaInHectares: 8, lastUpdated: '2024-05-20' },
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        FieldsApiService,
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    service = TestBed.inject(FieldsApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should fetch all fields when no query is given', () => {
    service.getFields().subscribe((fields) => {
      expect(fields.length).toBe(2);
      expect(fields[0].name).toBe('Sonnenfeld');
    });

    const req = httpMock.expectOne('http://localhost:5139/api/fields');
    expect(req.request.method).toBe('GET');
    req.flush(mockFields);
  });

  it('should append search param to the request', () => {
    service.getFields({ search: 'sonnen' }).subscribe();

    const req = httpMock.expectOne((r) => r.url.includes('/api/fields'));
    expect(req.request.params.get('search')).toBe('sonnen');
    req.flush([]);
  });

  it('should append cropType and status params', () => {
    service.getFields({ cropType: 'Corn', status: 'Active' }).subscribe();

    const req = httpMock.expectOne((r) => r.url.includes('/api/fields'));
    expect(req.request.params.get('cropType')).toBe('Corn');
    expect(req.request.params.get('status')).toBe('Active');
    req.flush([]);
  });

  it('should append bounding box params when provided', () => {
    service.getFields({ minLat: 48, minLng: 11, maxLat: 49, maxLng: 12 }).subscribe();

    const req = httpMock.expectOne((r) => r.url.includes('/api/fields'));
    expect(req.request.params.get('minLat')).toBe('48');
    expect(req.request.params.get('maxLat')).toBe('49');
    req.flush([]);
  });
});
