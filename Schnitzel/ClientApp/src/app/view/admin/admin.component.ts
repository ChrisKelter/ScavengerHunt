import {Component, Inject, OnInit} from '@angular/core';
import {UserService} from "../../service/user.service";
import {AuthenticationService} from "../../authentication/authentication.service";
import {Router} from "@angular/router";
import {PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {MenuItem} from "primeng/api";
import {User} from "../../model/user";

@Component({
  selector: 'app-admin',
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.css']
})
export class AdminComponent implements OnInit {
  userItems: MenuItem[] = [];
  menuItems: MenuItem[] = []
  userDisplayName?: string
  user?: User

  constructor(private userService: UserService, private authService: AuthenticationService, private router: Router, @Inject(PUBLIC_FALLBACK_PAGE_URI) private publicFallbackPageUri: string) {
    this.userItems = [
      {
        label: 'Zur Anwendung',
        icon: 'pi pi-database',
        routerLink: '/secured',
      },
      {
        label: 'Abmelden',
        icon: 'pi pi-fw pi-sign-out',
        command: () => this.authService.logout()
      }
    ];

    this.menuItems = [
      {
        label: 'Orte',
        icon: 'pi pi-map',
        routerLink: 'place'
      },
      {
        label: 'Studienrichtungen',
        icon: 'fa-solid fa-graduation-cap',
        routerLink: 'subject'
      },
      {
        label: 'Benutzer',
        icon: 'pi pi-user',
        routerLink: 'user',
      },
      {
        label: 'Punktestand',
        icon: 'pi pi-star',
        routerLink: 'scoreboard',
      },
      {
        label: 'Configuration',
        icon: 'pi pi-cog',
        routerLink: 'configuration'
      },
      {
        label: 'Milestones',
        icon: 'pi pi-cog',
        routerLink: 'configuration'
      }
    ]
  }

  ngOnInit(): void {
    this.userService.current().subscribe(u => {
      this.user = u
      this.userDisplayName = this.user.firstName + ' ' + this.user.lastName
    })
  }

}
