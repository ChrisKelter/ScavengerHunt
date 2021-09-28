import {Component, OnInit} from '@angular/core';
import {AuthenticationService} from "../../service/authentication.service";
import {MenuItem} from "primeng/api";

@Component({
  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.scss']
})
export class MenuComponent implements OnInit {
  items: MenuItem[] | any;
  logoutMenu: MenuItem[] | any;
  name: string = ""
  isAdmin=false;

  constructor(private authService: AuthenticationService) {
  }

  ngOnInit(): void {
    this.authService.getName().subscribe(name => this.name = name);
    this.authService.isAdmin().subscribe(isAdmin=>this.isAdmin=isAdmin);

    this.items = [
      {
        label:'Orte',
        icon:'pi pi-fw pi-map-marker',
        routerLink: '/secured/admin/places',
        visible: this.isAdmin
      },
      {
        label: 'Studienrichtungen',
        icon: 'pi pi-share-alt',
        routerLink: '/secured/admin/subjects',
        visible: this.isAdmin
      },
      {
        label: 'Benutzer',
        icon: 'pi pi-users',
        routerLink: '/secured/admin/users',
        visible: this.isAdmin
      },
      {
        label: 'Konfiguration',
        icon: 'pi pi-cog',
        routerLink: '/secured/admin/config',
        visible: this.isAdmin
      },
      {
        label: 'Home',
        icon: 'pi pi-home',
        routerLink: '/secured/welcome',
        visible: !this.isAdmin
      },
      {
        label: 'Punktestand',
        icon: 'pi pi-star',
        routerLink: '/secured/scoreboard',
        visible: true
      }
    ];

    this.logoutMenu = [
      {
        label:'Abmelden',
        icon:'pi pi-fw pi-sign-out',
        command: () => { this.doLogout() },
      }
    ];
  }

  doLogout() {
    this.authService.logout();
  }
}
