 import {Component, OnDestroy, OnInit} from '@angular/core';
import {ChallengeService} from "../../service/challenge.service";
import {ChallengeStatus} from "../../model/ChallengeStatus";
 import {ChallengeDataRouteService} from "../../service/challenge-data-route.service";
 import {RxStompService} from "@stomp/ng2-stompjs";
 import {Subscription} from "rxjs";
 import {Router} from "@angular/router";
 import {environment} from "../../../environments/environment";

@Component({
  selector: 'app-challenge',
  providers: [ChallengeDataRouteService],
  templateUrl: './challenge.component.html',
  styleUrls: ['./challenge.component.scss']
})
export class ChallengeComponent implements OnInit, OnDestroy {
  status: ChallengeStatus | null = null;
  private socketSubscription: any;
  private dataSubscription: Subscription | any;

  constructor(private challengeService: ChallengeService,
              private rxStompService: RxStompService,
              private challengeDataRouteService: ChallengeDataRouteService,
              private router: Router) {
  }

  ngOnInit(): void {
    this.syncDataWithChildComponent();
    this.redirectToCurrentPage();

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

  onScanSuccess(qr: string) {
    this.challengeService.handIn(qr).subscribe((success)=>{
      if(success) this.loadStatus()
      else console.log("invalid code")
    })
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

}
