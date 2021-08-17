import {Component, OnDestroy, OnInit} from '@angular/core';
import {ChallengeDataRouteService} from "../../../service/challenge-data-route.service";
import {Subscription} from "rxjs";
import {ChallengeStatus} from "../../../model/ChallengeStatus";

@Component({
  selector: 'app-lobby',
  templateUrl: './lobby.component.html',
  styleUrls: ['./lobby.component.scss']
})
export class LobbyComponent implements OnInit, OnDestroy  {
  dataSubscription: Subscription | any;
  status: ChallengeStatus | any;

  constructor(private challengeDataRouteService: ChallengeDataRouteService) { }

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

}
