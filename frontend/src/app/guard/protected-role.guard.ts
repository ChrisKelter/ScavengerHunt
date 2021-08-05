import {Inject, Injectable} from '@angular/core';
import {ActivatedRouteSnapshot, CanActivate, CanActivateChild, RouterStateSnapshot, UrlTree} from '@angular/router';
import {asyncScheduler, Observable, scheduled} from 'rxjs';
import {PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {DOCUMENT} from "@angular/common";
import {map, zipAll} from "rxjs/operators";
import {UserRole} from "../model/UserRole";
import {AuthenticationService} from "../service/authentication.service";

@Injectable({
  providedIn: 'root'
})
export class ProtectedRoleGuard implements CanActivate, CanActivateChild {
  constructor(private authService: AuthenticationService,
              @Inject(PUBLIC_FALLBACK_PAGE_URI) private publicFallbackPageUri: string,
              @Inject(DOCUMENT) private readonly document: Document) {
  }

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    const expectedRoles: UserRole[] = route.data.roles as UserRole[];

    const isAuthorized = this.authService.isAuthorized();
    const hasRoles = this.authService.hasRoles(expectedRoles);

    return scheduled([isAuthorized, hasRoles], asyncScheduler)
      .pipe(zipAll()).pipe(map(res => {
        return res.every(r => r);
      }));
  }

  canActivateChild(
    childRoute: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    return this.canActivate(childRoute, state);
  }

}
