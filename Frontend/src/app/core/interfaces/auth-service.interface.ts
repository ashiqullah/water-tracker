import { Observable } from 'rxjs';

export interface IAuthService {
  register(dto: { fullName: string; email: string; password: string }): Observable<void>;
  login(dto: { email: string; password: string }): Observable<{ accessToken: string; expiresAtUtc: string }>;
  logout(): void;
  readonly token: string | null;
  readonly isLoggedIn: boolean;
  readonly isAdmin: boolean;
}
