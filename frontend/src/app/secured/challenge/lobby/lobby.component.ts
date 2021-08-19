import {Component, OnDestroy, OnInit} from '@angular/core';
import {ChallengeDataRouteService} from "../../../service/challenge-data-route.service";
import {Subscription} from "rxjs";
import {ChallengeStatus} from "../../../model/ChallengeStatus";
import {ChallengeService} from "../../../service/challenge.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-lobby',
  templateUrl: './lobby.component.html',
  styleUrls: ['./lobby.component.scss']
})
export class LobbyComponent implements OnInit, OnDestroy  {
  dataSubscription: Subscription | any;
  status: ChallengeStatus | any;
  player: string[] = ['Test', 'Test2', 'Test3'];

  constructor(private challengeDataRouteService: ChallengeDataRouteService,
              private challengeSerivce: ChallengeService,
              private router: Router) { }

  ngOnInit(): void {
    this.loadCurrentChallengeStatus();
    this.challengeDataRouteService.sendParentNotification(); // say challenge component to send challenge status
  }

  ngOnDestroy() {
    this.dataSubscription.unsubscribe();
  }

  loadCurrentChallengeStatus(): void {
    this.dataSubscription = this.challengeDataRouteService.challengeStatus$.subscribe(status => {
      if (status) {
        this.status = status;
        // TODO load player of current challenge
      }
    });
  }

  doStart(): void {
    this.challengeSerivce.start().subscribe(
      success => {},
      error => {}
    )
  }

}
