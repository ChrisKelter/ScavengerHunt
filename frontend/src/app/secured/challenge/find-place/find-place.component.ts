import {Component, OnDestroy, OnInit} from '@angular/core';
import {Subscription} from "rxjs";
import {ChallengeStatus} from "../../../model/ChallengeStatus";
import {ChallengeDataRouteService} from "../../../service/challenge-data-route.service";
import {ChallengeService} from "../../../service/challenge.service";
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-find-place',
  templateUrl: './find-place.component.html',
  styleUrls: ['./find-place.component.scss'],
  providers: [MessageService],
})
export class FindPlaceComponent implements OnInit, OnDestroy {
  dataSubscription: Subscription | any;
  status: ChallengeStatus | any;

  constructor(private challengeDataRouteService: ChallengeDataRouteService,
              private challengeService: ChallengeService,
              private messageService: MessageService) {
  }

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
      }
    });
  }

  onScanSuccess(qr: string) {
    this.challengeService.handIn(qr).subscribe((success) => {
      if (success) {
        this.messageService.add({severity: 'success', summary: 'Ort erfolgreich gescannt.', life:5000 })
      } else {
        this.messageService.add({severity: 'error', summary: 'Falscher Ort.', life:5000 })
      }
    })
  }

}
