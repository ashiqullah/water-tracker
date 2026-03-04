import { Observable } from 'rxjs';

export interface UserAdminDto {
  id: string;
  fullName: string;
  email: string;
  emailConfirmed: boolean;
  isActive: boolean;
  lockoutEndUtc: string | null;
}

export interface UserAdminDetailsDto {
  id: string;
  fullName: string;
  email: string;
  emailConfirmed: boolean;
  isActive: boolean;
  roles: string[];
  totalEntries: number;
  totalMl: number;
}

export interface IAdminUsersApiService {
  list(search?: string): Observable<UserAdminDto[]>;
  get(id: string): Observable<UserAdminDetailsDto>;
  setActive(id: string, isActive: boolean): Observable<void>;
  delete(id: string): Observable<void>;
}
