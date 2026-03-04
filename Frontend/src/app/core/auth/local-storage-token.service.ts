import { Injectable } from '@angular/core';
import { TokenStorage } from './token-storage';

const TOKEN_KEY = 'wt_token';

@Injectable({ providedIn: 'root' })
export class LocalStorageTokenService implements TokenStorage {
  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  setToken(token: string): void {
    localStorage.setItem(TOKEN_KEY, token);
  }

  removeToken(): void {
    localStorage.removeItem(TOKEN_KEY);
  }
}
