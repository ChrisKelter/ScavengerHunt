import {Component, Inject, OnInit} from '@angular/core';
import {TeamService} from "../../service/team.service";
import {ConfirmationService, MenuItem} from "primeng/api";
import {Router} from "@angular/router";
import {TeamStatus} from "../../model/teamStatus";
import * as Leaflet from 'leaflet';
import {Team} from "../../model/team";
import {User} from "../../model/user";
import {UserService} from "../../service/user.service";
import {AuthenticationService} from "../../authentication/authentication.service";
import {PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {TeamSignalrService} from "../../service/signalr/team-signalr.service";

@Component({
  selector: 'app-game',
  templateUrl: './game.component.html',
  styleUrls: ['./game.component.css'],
  providers: [ConfirmationService]
})
export class GameComponent implements OnInit {
  user?: User;
  gameMenuItems: MenuItem[] = [];
  userItems: MenuItem[] = []
  userDisplayName?: string

  sidebars = {
    map: false,
    manual: false,
    code: false,
    score: false,
  }
  team: Team | undefined
  osMap: any;
  isAdmin = false

  constructor(private router: Router,
              private confirmationService: ConfirmationService,
              private userService: UserService,
              private teamService: TeamService,
              private authService: AuthenticationService,
              @Inject(PUBLIC_FALLBACK_PAGE_URI) private publicFallbackPageUri: string) {
    this.gameMenuItems = [
      {
        label:'Campuskarte',
        icon:'pi pi-fw pi-map',
        command: () => this.sidebars.map = true
      },
      {
        label: 'Anleitung',
        icon: 'pi pi-fw pi-question-circle',
        command: () => this.sidebars.manual = true
      },
      {
        label: 'Punktestand',
        icon: 'pi pi-star',
        command: () => this.sidebars.score = true
      },
      {
        label:'Teamzugangscode',
        icon:'pi pi-fw pi-key',
        command: () => this.sidebars.code = true
      },
      {
        label:'Team verlassen',
        icon:'pi pi-fw pi-user-minus',
        command: () => this.doConfirmLeave()
      }
    ]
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
    this.loadCurrentTeam()
    this.loadCurrentUser()
  }

  private loadCurrentTeam(): void {
    this.teamService.current().subscribe(
      t => {
        if (t) {
          this.team = t;
          this.redirectAccordingToTeamState(t.status);
        } else {
          this.navigate(['secured/welcome']).then()
        }
      }
    )
  }

  private loadCurrentUser(): void {
    this.userService.current().subscribe(u => {
      this.user = u
      this.userDisplayName = this.user.firstName + ' ' + this.user.lastName
    });
  }

  private redirectAccordingToTeamState(status: TeamStatus) {
    switch (status) {
      case TeamStatus.Lobby:
        this.navigate(['/game/lobby']).then();
        break;
      case TeamStatus.Searching:
        this.navigate(['/game/searching']).then();
        break;
      case TeamStatus.Finished:
        this.navigate(['/game/finished']).then();
        break;
    }
  }

  doConfirmLeave(): void {
    this.confirmationService.confirm({
      message: 'Wollen Sie das Team wirklich verlassen?',
      header: 'Team verlassen',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Ja',
      rejectLabel: 'Nein',
      accept: () => this.doLeaveTeam(),
      reject: () => {
      }
    });
  }

  doLeaveTeam(): void {
    this.teamService.leave().subscribe(
      () => this.navigate(['/secured/welcome']).then(),
      () => {
        // maybe other error handlilng
        this.navigate(['/secured/welcome']).then()
      }
    );
  }

  renderMap(): void {
    if (!this.osMap) {
      this.osMap = Leaflet.map("map").setView([47.2640784, 11.3443807], 16.4);
      Leaflet.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        attribution:
          '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
      }).addTo(this.osMap);
    } else {
      this.resetMap();
    }
  }

  resetMap(): void {
    this.osMap.setView([47.2640784, 11.3443807], 16);
  }

  navigate(path: string[]): Promise<boolean> {
    return this.router.navigate(path, {replaceUrl: true})
  }

}
