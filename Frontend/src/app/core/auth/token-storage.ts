import { InjectionToken } from '@angular/core';

/** Abstraction for token persistence. Allows swapping storage (e.g. localStorage vs sessionStorage) without changing AuthService. */
export interface TokenStorage {
  getToken(): string | null;
  setToken(token: string): void;
  removeToken(): void;
}

export const TOKEN_STORAGE = new InjectionToken<TokenStorage>('TokenStorage');
