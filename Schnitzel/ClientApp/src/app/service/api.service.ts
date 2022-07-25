import {Inject, Injectable} from '@angular/core';
import {HttpClient, HttpParams} from "@angular/common/http";
import {Observable} from "rxjs";

export interface IApiService {
  get: (endpoint: string, params?: HttpParams) => Observable<any>;
  put: (endpoint: string, params?: HttpParams) => Observable<any>;
  post: (endpoint: string, body: any, params?: HttpParams) => Observable<any>;
  delete: (endpoint: string, params?: HttpParams) => Observable<any>;
}

@Injectable({
  providedIn: 'root'
})
export class ApiService implements IApiService {
  private readonly baseApiUrl: string

  constructor(private http: HttpClient, @Inject('BASE_URL') baseUrl: string) {
    this.baseApiUrl = baseUrl + 'api';
  }

  public get<T>(endpoint: string, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.get<T>(this.baseApiUrl + endpoint, {params});
    }
    return this.http.get<T>(this.baseApiUrl + endpoint);
  }

  public put<T>(endpoint: string, body: any, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.put<T>(this.baseApiUrl + endpoint, body, {params});
    }
    return this.http.put<T>(this.baseApiUrl + endpoint, body);
  }

  public post<T>(endpoint: string, body: any, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.post<T>(this.baseApiUrl + endpoint, body, {params});
    }
    return this.http.post<T>(this.baseApiUrl + endpoint, body);
  }

  public delete<T>(endpoint: string, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.delete<T>(this.baseApiUrl + endpoint, {params});
    }
    return this.http.delete<T>(this.baseApiUrl + endpoint);
  }
}

export abstract class AbstractApiService {
  protected readonly baseEndpoint: string;
  constructor(baseEndpoint: string) {
    this.baseEndpoint = baseEndpoint;
  }

  protected endpoint(endpoint?: string): string {
    if (!endpoint)
      return this.baseEndpoint;
    return this.baseEndpoint + endpoint;
  }
}

