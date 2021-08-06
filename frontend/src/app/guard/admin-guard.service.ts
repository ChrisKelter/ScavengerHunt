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
import {DOCUMENT} from "@angular/common";
import {map, zipAll} from "rxjs/operators";
import {UserRole} from "../model/UserRole";
import {AuthenticationService} from "../service/authentication.service";

@Injectable({
  providedIn: 'root'
})
export class AdminGuard implements CanActivate, CanActivateChild {
  constructor(private authService: AuthenticationService, private router: Router,
              @Inject(PUBLIC_FALLBACK_PAGE_URI) private publicFallbackPageUri: string,
              @Inject(DOCUMENT) private readonly document: Document) {
  }

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    const isAuthorized = this.authService.isAuthorized();
    const isAdmin = this.authService.isAdmin();

    return scheduled([isAuthorized, isAdmin], asyncScheduler)
      .pipe(zipAll()).pipe(map(res => {
        if (res.every(r => r)){
          return true
        }else {
          this.router.navigate(['secured'])
          return false
        }
      }));
  }

  canActivateChild(
    childRoute: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    return this.canActivate(childRoute, state);
  }

}
