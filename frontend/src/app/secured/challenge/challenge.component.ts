import {Component, ElementRef, OnDestroy, OnInit, Renderer2, ViewChild} from '@angular/core';
import {ChallengeService} from "../../service/challenge.service";
import {ChallengeStatus} from "../../model/ChallengeStatus";
import {ChallengeDataRouteService} from "../../service/challenge-data-route.service";
import {RxStompService} from "@stomp/ng2-stompjs";
import {Subscription} from "rxjs";
import {Router} from "@angular/router";
import {environment} from "../../../environments/environment";
import {SelectedMenuItem} from "./challenge-menu/SelectedMenuItem";
import {ConfirmationService} from "primeng/api";
import {Status} from "../../model/Status";
import {TeamService} from "../../service/team.service";
import * as Leaflet from 'leaflet';

@Component({
  selector: 'app-challenge',
  providers: [ChallengeDataRouteService, ConfirmationService],
  templateUrl: './challenge.component.html',
  styleUrls: ['./challenge.component.scss']
})
export class ChallengeComponent implements OnInit, OnDestroy {
  status: ChallengeStatus | null = null;
  private socketSubscription: any;
  private dataSubscription: Subscription | any;

  sidebars = {
    map: false,
    manual: false,
    code: false
  }

  osMap: any;

  constructor(private challengeService: ChallengeService,
              private rxStompService: RxStompService,
              private challengeDataRouteService: ChallengeDataRouteService,
              private router: Router,
              private confirmationService: ConfirmationService,
              private teamService: TeamService,
              private renderer: Renderer2) {
  }

  ngOnInit(): void {
    this.syncDataWithChildComponent();
    this.redirectToCurrentPage();
  }

  ngOnDestroy(): void {
    this.dataSubscription.unsubscribe();
    if (this.socketSubscription) {
      this.socketSubscription.unsubscribe();
    }
  }

  private syncDataWithChildComponent() {
    this.dataSubscription = this.challengeDataRouteService.notifyParent$.subscribe(sync => {
      if (sync && this.status) {
        this.challengeDataRouteService.addChallengeStatus(this.status);
      }
    });
  }

  redirectToCurrentPage(): void {
    this.challengeService.status().subscribe(
      status => {
        this.status = status;
        this.updateStatusBySocket();
        this.challengeDataRouteService.addChallengeStatus(this.status);
        this.redirectChallenge(this.status);
      },
      error => { this.router.navigate(['/secured/welcome']) });
  }

  private redirectChallenge(status: ChallengeStatus) {
    switch (status.state) {
      case Status.LOBBY:
        this.router.navigate(['/secured/challenge/lobby']);
        break;
      case Status.PLACE:
        this.router.navigate(['/secured/challenge/place']);
        break;
      case Status.FINISHED:
        this.router.navigate(['/secured/challenge/finished']);
        break;
    }
  }

  private updateStatusBySocket() {
    if (!this.socketSubscription) {
      const gameChannel = environment.socketChannel + '/' + this.status!!.teamId;
      this.socketSubscription = this.rxStompService.watch(gameChannel).subscribe(next => {
          if (next.body && next.body === 'update') {
            this.redirectToCurrentPage();
          }
        }
      );
    }
  }

  onMenuClick(selectedItem: SelectedMenuItem): void {
    switch (selectedItem) {
      case SelectedMenuItem.MAP:
        this.sidebars.map = true;
        break;
      case SelectedMenuItem.CODE:
        this.sidebars.code = true;
        break;
      case SelectedMenuItem.LEAVE:
        this.doConfirmLeave();
        break;
      case SelectedMenuItem.MANUAL:
        this.sidebars.manual = true;
        break;
      case SelectedMenuItem.QUIT:
        this.doConfirmQuit();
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
      accept: () => { },
      reject: () => { }
    });
  }

  doConfirmQuit(): void {
    this.confirmationService.confirm({
      message: 'Wollen Sie das Spiel wirklich beenden? Das Spiel endet in diesem Fall für alle Spieler*innen des Teams.',
      header: 'Spiel verlassen',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Ja',
      rejectLabel: 'Nein',
      accept: () => { },
      reject: () => { }
    });
  }

  doQuitChallenge(): void {
    this.challengeService.quit().subscribe(
      success => this.router.navigate(['/secured/welcome']),
      error => {}
    );
  }

  doLeaveTeam(): void {
    if (!this.status?.teamId) {
      this.router.navigate(['/secured/welcome']);
      return;
    }

    this.teamService.leave(this.status.teamId).subscribe(
      success => this.router.navigate(['/secured/welcome']),
      error => {}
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

}
