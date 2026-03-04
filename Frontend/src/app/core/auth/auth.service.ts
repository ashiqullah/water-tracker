import { Inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { TokenStorage, TOKEN_STORAGE } from './token-storage';
import { IAuthService } from '../interfaces/auth-service.interface';

export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService implements IAuthService {
  private readonly authUrl = `${environment.apiUrl}/api/auth`;

  constructor(
    private http: HttpClient,
    @Inject(TOKEN_STORAGE) private tokenStorage: TokenStorage
  ) {}

  register(dto: RegisterRequest) {
    return this.http.post<void>(`${this.authUrl}/register`, dto);
  }

  login(dto: LoginRequest) {
    return this.http.post<AuthResponse>(`${this.authUrl}/login`, dto).pipe(
      tap(res => this.tokenStorage.setToken(res.accessToken))
    );
  }

  logout() {
    this.tokenStorage.removeToken();
  }

  get token(): string | null {
    return this.tokenStorage.getToken();
  }

  get isLoggedIn(): boolean {
    return !!this.token;
  }

  /** True if the current token has the Admin role. */
  get isAdmin(): boolean {
    const t = this.token;
    if (!t) return false;
    const payload = this.getJwtPayload(t);
    return payload ? this.hasAdminRole(payload) : false;
  }

  private getJwtPayload(token: string): Record<string, unknown> | null {
    try {
      const payload = token.split('.')[1];
      const json = atob(payload.replace(/-/g, '+').replace(/_/g, '/'));
      return JSON.parse(json) as Record<string, unknown>;
    } catch {
      return null;
    }
  }

  private hasAdminRole(payload: Record<string, unknown>): boolean {
    const role1 = payload?.['role'];
    if (role1 === 'Admin') return true;
    if (Array.isArray(role1) && role1.includes('Admin')) return true;
    const roleClaim = payload?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
    if (roleClaim === 'Admin') return true;
    if (Array.isArray(roleClaim) && roleClaim.includes('Admin')) return true;
    return false;
  }
}