import {Injectable} from '@angular/core';
import {HttpClient, HttpErrorResponse, HttpRequest, HttpStatusCode} from "@angular/common/http";
import {catchError, map} from "rxjs/operators";
import {Observable, of, throwError} from "rxjs";
import {AuthService} from "ngx-auth";
import {UserRole} from "../model/UserRole";
import {User} from "../model/User";
import {Router} from "@angular/router";

const accessTokenKey = "accessToken";
const refreshTokenKey = "refreshToken";
const jwtBodyKey = "jwtBody"

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService implements AuthService {

  constructor(private http: HttpClient, private router: Router) {
  }

  isAuthorized(): Observable<boolean> {
    return of(!!sessionStorage.getItem(refreshTokenKey));
  }

  getAccessToken(): Observable<string> {
    return of(sessionStorage.getItem(accessTokenKey) ?? '');
  }

  refreshToken(): Observable<any> {
    const refreshToken = sessionStorage.getItem('refreshToken');
    return this.http
      .post<AuthResponse>('/auth/refresh', {refreshToken})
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

  refreshShouldHappen(response: HttpErrorResponse, request?: HttpRequest<any>): boolean {
    return response.status === HttpStatusCode.Unauthorized;
  }

  verifyRefreshToken(request: HttpRequest<any>): boolean {
    return request.url.includes('/auth/')
  }

  register(request: RegisterRequest): Observable<User> {
    return this.http
      .post<User>('/auth/register', request);
  }

  public login(username: string, password: string): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>('/auth/login', {username, password})
      .pipe(
        map(success => {
          AuthenticationService.storeTokens(success);
          return success;
        })
      );
  }

  public logout() {
    sessionStorage.removeItem(accessTokenKey);
    sessionStorage.removeItem(refreshTokenKey);
    sessionStorage.removeItem(jwtBodyKey);
    this.router.navigate(['/login']);
  }

  public isAdmin() {
    return this.hasRoles([UserRole.ADMIN])
  }

  public hasRoles(roles: UserRole[]): Observable<boolean> {
    return this.getAccessToken().pipe(map(accessToken => {
        if (!accessToken) return false
        const jwt = AuthenticationService.parseJwt(accessToken)
        return roles.every(role => jwt.roles.includes(role))
      }
    ))
  }

  public getName(): Observable<string> {
    return this.getAccessToken().pipe(map(accessToken => {
        if (!accessToken) return ""
        const jwt = AuthenticationService.parseJwt(accessToken)
        return jwt.sub
      }
    ))
  }

  private static storeTokens(response: AuthResponse): void {
    sessionStorage.setItem(accessTokenKey, response.accessToken);
    sessionStorage.setItem(refreshTokenKey, response.refreshToken);
  }

  private static parseJwt(jwt: string): JwtBody {
    return JSON.parse(atob(jwt.split('.')[1]))
  }

  requestPasswordReset(username: string): Observable<any> {
    return this.http
      .post<AuthResponse>('/auth/requestPasswordReset', {username})
  }

  resetPassword(token: string, username: string, password: string): Observable<any> {
    return this.http
      .post<AuthResponse>('/auth/resetPassword', {token, username, password})
  }

}

export class RegisterRequest {
  constructor(
    readonly username: string,
    readonly password: string,
    readonly subjectId: number,
    readonly firstName: string,
    readonly lastName: string,
    readonly email: string,
    readonly mobile: string
  ) {
  }
}

class AuthResponse {
  constructor(
    readonly accessToken: string,
    readonly refreshToken: string) {
  }
}

class JwtBody {
  constructor(
    readonly exp: number = 0,
    readonly iat: number = 0,
    readonly roles: UserRole[] = [],
    readonly sub: string = "") {
  }
}
