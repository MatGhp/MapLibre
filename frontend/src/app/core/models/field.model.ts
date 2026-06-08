export interface Field {
  id: number;
  name: string;
  cropType: string;
  status: string;
  latitude: number;
  longitude: number;
  areaInHectares: number;
  lastUpdated: string;
}

export interface FieldQuery {
  search?: string;
  cropType?: string;
  status?: string;
  minLat?: number;
  minLng?: number;
  maxLat?: number;
  maxLng?: number;
}

export const CROP_TYPES = ['Corn', 'Wheat', 'Sugar beet', 'Barley', 'Rapeseed'] as const;
export const FIELD_STATUSES = ['Planned', 'Active', 'Harvested', 'Needs inspection'] as const;
