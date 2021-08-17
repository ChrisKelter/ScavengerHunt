import { Component, OnInit } from '@angular/core';
import {MenuItem} from "primeng/api";
import {AuthenticationService} from "../../../service/authentication.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-challenge-menu',
  templateUrl: './challenge-menu.component.html',
  styleUrls: ['./challenge-menu.component.scss']
})
export class ChallengeMenuComponent implements OnInit {
  items: MenuItem[] | any;
  logoutMenu: MenuItem[] | any;
  name: string | undefined;

  constructor(private authService: AuthenticationService,
              private router: Router) { }

  ngOnInit(): void {
    this.authService.getName().subscribe(name => this.name = name)

    this.items = [
      {
        label:'Campuskarte',
        icon:'pi pi-fw pi-map',
      },
      {
        label:'Teamzugangscode',
        icon:'pi pi-fw pi-key',
      },
      {
        label:'Team verlassen',
        icon:'pi pi-fw pi-user-minus',
      },
      {
        label:'Spiel beenden',
        icon:'pi pi-fw pi-power-off',
      },
      {
        label:'Anleitung',
        icon:'pi pi-fw pi-question-circle'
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
    this.router.navigate(['/login']);
  }

}
