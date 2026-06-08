import { Component, EventEmitter, Input, Output } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import {
  IonButton,
  IonCard,
  IonCardContent,
  IonCardHeader,
  IonCardTitle,
  IonChip,
  IonLabel,
} from '@ionic/angular/standalone';
import { Field } from '../../../../core/models/field.model';

@Component({
  selector: 'app-field-details-card',
  standalone: true,
  imports: [
    DatePipe,
    DecimalPipe,
    IonCard,
    IonCardHeader,
    IonCardTitle,
    IonCardContent,
    IonChip,
    IonLabel,
    IonButton,
  ],
  templateUrl: './field-details-card.component.html',
  styleUrl: './field-details-card.component.scss',
})
export class FieldDetailsCardComponent {
  @Input() field!: Field;
  @Output() closed = new EventEmitter<void>();
}
