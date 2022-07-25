import {Inject, Injectable} from '@angular/core';
import {
  ActivatedRouteSnapshot,
  CanActivate,
  CanActivateChild,
  Router,
  RouterStateSnapshot,
  UrlTree
} from '@angular/router';
import {asyncScheduler, Observable, scheduled} from 'rxjs';
import {PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {AuthenticationService} from "./authentication.service";
import {UserRole} from "../model/userRole";
import {map, zipAll} from "rxjs/operators";
import {DOCUMENT} from "@angular/common";
import {ACCESS_DENIED_FALLBACK_PAGE_URI} from "./tokens";


@Injectable({
  providedIn: 'root'
})
export class ProtectedRoleGuard implements CanActivate, CanActivateChild {
  constructor(private authService: AuthenticationService,
              @Inject(ACCESS_DENIED_FALLBACK_PAGE_URI) private accessDeniedFallbackPageUri: string,
              @Inject(DOCUMENT) private readonly document: Document,
              private router: Router) {
  }
  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    const expectedRoles: UserRole[] = route.data.roles as UserRole[];

    const isAuthorized = this.authService.isAuthorized();
    const hasRoles = this.authService.hasRoles(expectedRoles);

    return scheduled([isAuthorized, hasRoles], asyncScheduler)
      .pipe(zipAll()).pipe(map(res => {
        const authAndRoleAccess =  res.every(r => r);
        if (!authAndRoleAccess) {
          this.router.navigate([this.accessDeniedFallbackPageUri]).then();
        }
        return authAndRoleAccess;
      }));
  }
  canActivateChild(
    childRoute: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    return this.canActivate(childRoute, state);
  }
}
