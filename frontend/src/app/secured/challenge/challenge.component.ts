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

  mapOptions: any;
  // mapOverlays: any[];

  constructor(private challengeService: ChallengeService,
              private rxStompService: RxStompService,
              private challengeDataRouteService: ChallengeDataRouteService,
              private router: Router,
              private confirmationService: ConfirmationService) {
  }

  ngOnInit(): void {
    this.syncDataWithChildComponent();
    this.redirectToCurrentPage();
    this.mapOptions = {
      center: {lat: 47.2640784, lng: 11.3443807},
      zoom: 17
    };

    //this.loadStatus();
  }

  ngOnDestroy(): void {
    this.dataSubscription.unsubscribe();
    if (this.socketSubscription) {
      this.socketSubscription.unsubscribe();
    }
  }

  private loadStatus() {
    this.challengeService.status().subscribe(
      (status) => this.status = status,
      (error) => console.error(error)
    )
  }

   // NEW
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
      error => { this.router.navigate(['/home']) });
  }

  private redirectChallenge(status: ChallengeStatus) {
    /*switch (game.gameState) {
      case GameState.LOBBY:
        this.router.navigate(['/game/lobby']);
        break;
      case GameState.CATEGORY_WAIT:
        this.router.navigate(['/game/category']);
        break;
      case GameState.CATEGORY_RUNNING:
        this.router.navigate(['/game/question']);
        break;
      case GameState.CATEGORY_CHECK:
        this.router.navigate(['/game/check']);
        break;
      case GameState.FINISHED:
        this.router.navigate(['/game/finished/id']);
        break;
    }*/
  }

  private updateStatusBySocket() {
    if (!this.socketSubscription) {
      const gameChannel = environment.socketChannel + '/' + 'teamID'; // TODO: add team id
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

}
