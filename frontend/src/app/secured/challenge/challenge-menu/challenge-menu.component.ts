import {Component, EventEmitter, OnInit, Output} from '@angular/core';
import {MenuItem} from "primeng/api";
import {AuthenticationService} from "../../../service/authentication.service";
import {Router} from "@angular/router";
import {SelectedMenuItem} from "./SelectedMenuItem";

@Component({
  selector: 'app-challenge-menu',
  templateUrl: './challenge-menu.component.html',
  styleUrls: ['./challenge-menu.component.scss']
})
export class ChallengeMenuComponent implements OnInit {
  items: MenuItem[] | any;
  logoutMenu: MenuItem[] | any;
  name: string | undefined;
  @Output() selectedMenuItem = new EventEmitter<SelectedMenuItem>();

  constructor(private authService: AuthenticationService,
              private router: Router) { }

  ngOnInit(): void {
    this.authService.getName().subscribe(name => this.name = name)

    this.items = [
      {
        label:'Campuskarte',
        icon:'pi pi-fw pi-map',
        command: () => { this.selectedMenuItem.emit(SelectedMenuItem.MAP); }
      },
      {
        label:'Anleitung',
        icon:'pi pi-fw pi-question-circle',
        command: () => { this.selectedMenuItem.emit(SelectedMenuItem.MANUAL) }
      },
      {
        label: 'Punktestand',
        icon: 'pi pi-star',
        command: () => { this.selectedMenuItem.emit(SelectedMenuItem.SCORE) }
      },
      {
        label:'Teamzugangscode',
        icon:'pi pi-fw pi-key',
        command: () => { this.selectedMenuItem.emit(SelectedMenuItem.CODE) }
      },
      {
        label:'Team verlassen',
        icon:'pi pi-fw pi-user-minus',
        command: () => { this.selectedMenuItem.emit(SelectedMenuItem.LEAVE) }
      },
      {
        label:'Spiel beenden',
        icon:'pi pi-fw pi-power-off',
        command: () => { this.selectedMenuItem.emit(SelectedMenuItem.QUIT) }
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
