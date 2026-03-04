import { Observable } from 'rxjs';

export interface WaterIntakeDto {
  id: string;
  date: string;
  amountMl: number;
}

export interface IWaterIntakeApiService {
  getByDate(date: string): Observable<WaterIntakeDto[]>;
  create(dto: { date: string; amountMl: number }): Observable<WaterIntakeDto>;
  update(id: string, dto: { date: string; amountMl: number }): Observable<WaterIntakeDto>;
  delete(id: string): Observable<void>;
}
