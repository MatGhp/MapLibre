import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  IonItem,
  IonSearchbar,
  IonSelect,
  IonSelectOption,
} from '@ionic/angular/standalone';
import { CROP_TYPES, FIELD_STATUSES } from '../../../../core/models/field.model';

@Component({
  selector: 'app-field-filters',
  standalone: true,
  imports: [
    FormsModule,
    IonSearchbar,
    IonSelect,
    IonSelectOption,
    IonItem,
  ],
  templateUrl: './field-filters.component.html',
  styleUrl: './field-filters.component.scss',
})
export class FieldFiltersComponent {
  @Input() search = '';
  @Input() cropType = '';
  @Input() status = '';

  @Output() searchChange = new EventEmitter<string>();
  @Output() cropTypeChange = new EventEmitter<string>();
  @Output() statusChange = new EventEmitter<string>();

  readonly cropTypes = CROP_TYPES;
  readonly statuses = FIELD_STATUSES;

  onSearchChange(value: string): void { this.searchChange.emit(value); }
  onCropTypeChange(value: string): void { this.cropTypeChange.emit(value); }
  onStatusChange(value: string): void  { this.statusChange.emit(value); }
}
