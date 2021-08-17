import {Component, OnDestroy, OnInit} from '@angular/core';
import {Subscription} from "rxjs";
import {ChallengeStatus} from "../../../model/ChallengeStatus";
import {ChallengeDataRouteService} from "../../../service/challenge-data-route.service";
import {ChallengeService} from "../../../service/challenge.service";

@Component({
  selector: 'app-find-place',
  templateUrl: './find-place.component.html',
  styleUrls: ['./find-place.component.scss']
})
export class FindPlaceComponent implements OnInit, OnDestroy {
  dataSubscription: Subscription | any;
  status: ChallengeStatus | any;

  constructor(private challengeDataRouteService: ChallengeDataRouteService,
              private challengeService: ChallengeService) { }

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

  onScanSuccess(qr: string) {
    this.challengeService.handIn(qr).subscribe((success)=>{
      // TODO handle that
      /*
      if(success) this.loadStatus()
      else console.log("invalid code")*/
    })
  }

}
