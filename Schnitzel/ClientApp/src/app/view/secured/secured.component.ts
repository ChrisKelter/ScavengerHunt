import {Component, Inject, OnInit} from '@angular/core';
import {UserService} from "../../service/user.service";
import {User} from "../../model/user";
import { MenuItem } from 'primeng/api';
import {PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {AuthenticationService} from "../../authentication/authentication.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-secured',
  templateUrl: './secured.component.html',
  styleUrls: ['./secured.component.css']
})
export class SecuredComponent implements OnInit {
  user?: User;
  userItems: MenuItem[] = [];
  userDisplayName?: string
  isAdmin = false


  constructor(private userService: UserService, private authService: AuthenticationService, private router: Router, @Inject(PUBLIC_FALLBACK_PAGE_URI) private publicFallbackPageUri: string) {
    this.userItems = [
      {
        label: 'Verwaltung',
        icon: 'pi pi-cog',
        routerLink: '/admin',
        visible: this.isAdmin
      },
      {
        label: 'Abmelden',
        icon: 'pi pi-fw pi-sign-out',
        command: () => {
          this.authService.logout();
          this.router.navigate([publicFallbackPageUri]).then();
        }
      }
    ];
  }

  ngOnInit(): void {
    this.authService.isAdmin().subscribe(a =>  this.isAdmin = a);
    this.loadCurrentUser()
  }

  loadCurrentUser(): void {
    this.userService.current().subscribe(u => {
      this.user = u
      this.userDisplayName = this.user.firstName + ' ' + this.user.lastName
    });
  }

}
