import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/field-map/field-map.page').then((m) => m.FieldMapPage),
  },
];

