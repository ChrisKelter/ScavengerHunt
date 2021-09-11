import {Component, OnDestroy, OnInit} from '@angular/core';
import {Subscription} from "rxjs";
import {ChallengeStatus} from "../../../model/ChallengeStatus";
import {ChallengeDataRouteService} from "../../../service/challenge-data-route.service";
import {TeamService} from "../../../service/team.service";
import {Team} from "../../../model/Team";

@Component({
  selector: 'app-finished',
  templateUrl: './finished.component.html',
  styleUrls: ['./finished.component.scss']
})
export class FinishedComponent implements OnInit, OnDestroy {
  dataSubscription: Subscription | undefined;
  status: ChallengeStatus | undefined;
  team: Team | undefined;

  constructor(private challengeDataRouteService: ChallengeDataRouteService, private teamService:TeamService) { }

  ngOnInit(): void {
    this.loadCurrentChallengeStatus();
    this.challengeDataRouteService.sendParentNotification(); // say challenge component to send challenge status
  }

  ngOnDestroy() {
    this.dataSubscription?.unsubscribe();
  }

  loadCurrentChallengeStatus(): void {
    this.dataSubscription = this.challengeDataRouteService.challengeStatus$.subscribe(status => {
      if (status) {
        this.status = status;
          this.teamService.load().subscribe(t => this.team = t);
      }
    });
  }
}
