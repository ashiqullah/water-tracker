import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BaseApiService } from '../api/base-api.service';
import {
  IAdminUsersApiService,
  UserAdminDto,
  UserAdminDetailsDto
} from '../interfaces/admin-users-api.interface';

export type { UserAdminDto, UserAdminDetailsDto };

@Injectable({ providedIn: 'root' })
export class AdminUsersApiService extends BaseApiService implements IAdminUsersApiService {
  constructor(http: HttpClient) {
    super(http, '/api/admin/users');
  }

  list(search?: string) {
    const params: Record<string, string> = {};
    if (search?.trim()) params['search'] = search.trim();
    return this.http.get<UserAdminDto[]>(this.baseUrl, { params });
  }

  get(id: string) {
    return this.http.get<UserAdminDetailsDto>(`${this.baseUrl}/${id}`);
  }

  setActive(id: string, isActive: boolean) {
    return this.http.patch<void>(`${this.baseUrl}/${id}/active`, { isActive });
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}