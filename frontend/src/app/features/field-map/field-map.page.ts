import { AsyncPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  IonContent,
  IonHeader,
  IonSpinner,
  IonTitle,
  IonToolbar,
} from '@ionic/angular/standalone';
import { FieldMapStateService } from '../../core/services/field-map-state.service';
import { Field } from '../../core/models/field.model';
import { FieldDetailsCardComponent } from './components/field-details-card/field-details-card.component';
import { FieldFiltersComponent } from './components/field-filters/field-filters.component';
import { MapViewComponent } from './components/map-view/map-view.component';

@Component({
  selector: 'app-field-map',
  standalone: true,
  imports: [
    AsyncPipe,
    IonHeader,
    IonToolbar,
    IonTitle,
    IonContent,
    IonSpinner,
    FieldFiltersComponent,
    MapViewComponent,
    FieldDetailsCardComponent,
  ],
  templateUrl: './field-map.page.html',
  styleUrl: './field-map.page.scss',
})
export class FieldMapPage {
  readonly state = inject(FieldMapStateService);

  // Local UI state — selected field is presentation-only, not part of global state
  selectedField: Field | null = null;

  // Filter model values (bound two-way via component outputs)
  search = '';
  cropType = '';
  status = '';

  onSearchChange(value: string): void {
    this.search = value;
    this.state.setSearch(value);
  }

  onCropTypeChange(value: string): void {
    this.cropType = value;
    this.state.setCropType(value);
  }

  onStatusChange(value: string): void {
    this.status = value;
    this.state.setStatus(value);
  }

  onFieldSelected(field: Field): void {
    this.selectedField = field;
  }

  onDetailsClosed(): void {
    this.selectedField = null;
  }
}
