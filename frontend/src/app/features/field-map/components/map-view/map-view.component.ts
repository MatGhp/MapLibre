import {
  Component,
  ElementRef,
  EventEmitter,
  Input,
  OnChanges,
  OnDestroy,
  OnInit,
  Output,
  ViewChild,
  SimpleChanges,
} from '@angular/core';
import { Map as MapLibreMap, Marker, NavigationControl, LngLatBounds } from 'maplibre-gl';
import { Field } from '../../../../core/models/field.model';

/**
 * Encapsulates all MapLibre GL JS logic.
 * The parent page only supplies fields and listens for selection events.
 */
@Component({
  selector: 'app-map-view',
  standalone: true,
  templateUrl: './map-view.component.html',
  styleUrl: './map-view.component.scss',
})
export class MapViewComponent implements OnInit, OnChanges, OnDestroy {
  @ViewChild('mapContainer', { static: true }) mapContainer!: ElementRef<HTMLDivElement>;

  @Input() fields: Field[] = [];
  @Output() fieldSelected = new EventEmitter<Field>();

  private map!: MapLibreMap;
  private markers: Marker[] = [];

  ngOnInit(): void {
    this.map = new MapLibreMap({
      container: this.mapContainer.nativeElement,
      // OpenFreeMap light style — no API key required
      style: 'https://tiles.openfreemap.org/styles/liberty',
      center: [11.08, 48.46],
      zoom: 10,
    });
    this.map.addControl(new NavigationControl(), 'top-right');
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['fields'] && this.map) {
      this.renderMarkers();
    }
  }

  ngOnDestroy(): void {
    this.map?.remove();
  }

  private renderMarkers(): void {
    // Remove stale markers
    this.markers.forEach((m) => m.remove());
    this.markers = [];

    if (!this.fields.length) return;

    const bounds = new LngLatBounds();

    this.fields.forEach((field) => {
      const el = document.createElement('div');
      el.className = 'field-marker';
      el.title = field.name;

      const marker = new Marker({ element: el })
        .setLngLat([field.longitude, field.latitude])
        .addTo(this.map);

      el.addEventListener('click', () => this.fieldSelected.emit(field));
      this.markers.push(marker);
      bounds.extend([field.longitude, field.latitude]);
    });

    // Fit map to visible fields with comfortable padding
    this.map.fitBounds(bounds, { padding: 60, maxZoom: 14, duration: 600 });
  }
}
