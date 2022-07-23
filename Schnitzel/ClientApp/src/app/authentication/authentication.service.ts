import {Inject, Injectable} from '@angular/core';
import {AuthService} from "ngx-auth";
import {HttpClient, HttpErrorResponse, HttpRequest} from "@angular/common/http";
import {Observable, of, throwError} from "rxjs";
import {AuthResponse} from "../dto/authResponse";
import {AuthRequest} from "../dto/authRequest";
import {UserRole} from "../model/userRole";
import {JwtHelperService} from "@auth0/angular-jwt";
import {catchError, map} from "rxjs/operators";

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService implements AuthService {
  private readonly authEndpoint = 'api/authentication';

  constructor(private http: HttpClient, @Inject('BASE_URL') private baseUrl: string) {
  }

  public isAuthorized(): Observable<boolean> {
    const isAuthorized: boolean = !!sessionStorage.getItem('accessToken');

    return of(isAuthorized);
  }

  public getAccessToken(): Observable<string> {
    const accessToken = sessionStorage.getItem('accessToken');

    return of(accessToken ?? "");
  }

  public refreshToken(): Observable<any> {
    const refreshToken = sessionStorage.getItem('refreshToken');

    return this.http
      .post<AuthResponse>(this.baseUrl + this.authEndpoint + '/refresh-token', {token: refreshToken})
      .pipe(
        map(success => {
          AuthenticationService.storeTokens(success);
          return success;
        }),
        catchError(
          (err) => {
            this.logout();
            return throwError(err);
          }
        ));
  }

  public refreshShouldHappen(response: HttpErrorResponse): boolean {
    return response.status === 401;
  }

  public verifyRefreshToken(req: HttpRequest<any>): boolean {
    return req.url.includes(this.authEndpoint);
  }

  public login(request: AuthRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(this.baseUrl + this.authEndpoint + '/login', request)
      .pipe(
        map(success => {
          AuthenticationService.storeTokens(success);
          return success;
        })
      );
  }

  socialLogin(token: string) {
    return this.http.post<AuthResponse>(this.baseUrl + this.authEndpoint + '/social', {token})
      .pipe(
        map(success => {
          AuthenticationService.storeTokens(success);
          return success;
        }),
        catchError(
          (err) => {
            this.logout();
            return throwError(err);
          }
        ));
  }

  public logout() {
    sessionStorage.removeItem('accessToken');
    sessionStorage.removeItem('refreshToken');
  }

  public hasRoles(roles: UserRole[]): Observable<boolean> {
    return this.getAccessToken().pipe(map(accessToken => {
      if (accessToken === "") {
        return false;
      }
      const helper = new JwtHelperService();
      const tokenPayload = helper.decodeToken(accessToken);
      const userRoles: UserRole[] = [].concat(tokenPayload.roles) as UserRole[];
      return roles.every(r => userRoles.includes(r))
      // OLD: return userRoles.some(r => roles.includes(r));
    }));
  }

  public getRoles(): Observable<UserRole[]> {
    return this.getAccessToken().pipe(map(accessToken => {
      if (accessToken === "") {
        throwError("There is no access token stored");
      }
      const helper = new JwtHelperService();
      const tokenPayload = helper.decodeToken(accessToken);
      return tokenPayload.roles as UserRole[];
    }));
  }

  private static storeTokens(response: AuthResponse): void {
    sessionStorage.setItem('accessToken', response.accessToken);
    sessionStorage.setItem('refreshToken', response.refreshToken);
  }

  public isAdmin(): Observable<boolean> {
    return this.hasRoles([UserRole.Admin, UserRole.User]);
  }
}
