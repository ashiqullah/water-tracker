import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

/**
 * Base API service. Subclasses set path to get a consistent baseUrl (environment.apiUrl + path).
 * Open/Closed: new API areas are added by extending this class, not by modifying it.
 */
export abstract class BaseApiService {
  protected readonly baseUrl: string;

  constructor(
    protected readonly http: HttpClient,
    path: string
  ) {
    this.baseUrl = `${environment.apiUrl}${path}`;
  }
}
