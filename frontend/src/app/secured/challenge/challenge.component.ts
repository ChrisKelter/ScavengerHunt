import {Component, OnDestroy, OnInit} from '@angular/core';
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
    code: false,
    score: false,
  }

  osMap: any;

  constructor(private challengeService: ChallengeService,
              private rxStompService: RxStompService,
              private challengeDataRouteService: ChallengeDataRouteService,
              private router: Router,
              private confirmationService: ConfirmationService,
              private teamService: TeamService) {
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
      () => this.navigate(['/secured/welcome']));
  }

  private redirectChallenge(status: ChallengeStatus) {
    switch (status.state) {
      case Status.LOBBY:
        this.navigate(['/secured/challenge/lobby']);
        break;
      case Status.PLACE:
        this.navigate(['/secured/challenge/place']);
        break;
      case Status.FINISHED:
        this.navigate(['/secured/challenge/finished']);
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
      case SelectedMenuItem.SCORE:
        this.sidebars.score = true;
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

  doConfirmQuit(): void {
    this.confirmationService.confirm({
      message: 'Wollen Sie das Spiel wirklich beenden? Das Spiel endet in diesem Fall für alle Spieler*innen des Teams.',
      header: 'Spiel verlassen',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Ja',
      rejectLabel: 'Nein',
      accept: () => this.doQuitChallenge(),
      reject: () => {
      }
    });
  }

  doQuitChallenge(): void {
    this.challengeService.quit().subscribe(
      () => this.navigate(['/secured/welcome']),
      () => {
      }
    );
  }

  doLeaveTeam(): void {
    if (!this.status?.teamId) {
      this.navigate(['/secured/welcome']);
      return;
    }

    this.teamService.leave().subscribe(
      () => this.navigate(['/secured/welcome']),
      () => {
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
