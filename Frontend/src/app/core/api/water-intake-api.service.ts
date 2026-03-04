import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BaseApiService } from './base-api.service';
import { IWaterIntakeApiService, WaterIntakeDto } from '../interfaces/water-intake-api.interface';

export type { WaterIntakeDto };

@Injectable({ providedIn: 'root' })
export class WaterIntakeApiService extends BaseApiService implements IWaterIntakeApiService {
  constructor(http: HttpClient) {
    super(http, '/api/water-intake');
  }

  getByDate(date: string) {
    return this.http.get<WaterIntakeDto[]>(`${this.baseUrl}/by-date`, { params: { date } });
  }

  create(dto: { date: string; amountMl: number }) {
    return this.http.post<WaterIntakeDto>(this.baseUrl, dto);
  }

  update(id: string, dto: { date: string; amountMl: number }) {
    return this.http.put<WaterIntakeDto>(`${this.baseUrl}/${id}`, dto);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}