import {Component, OnInit} from '@angular/core';
import {ChallengeService} from "../../service/challenge.service";
import {ChallengeStatus} from "../../model/ChallengeStatus";

@Component({
  selector: 'app-challenge',
  templateUrl: './challenge.component.html',
  styleUrls: ['./challenge.component.scss']
})
export class ChallengeComponent implements OnInit {
  status: ChallengeStatus | null = null;
  error: string | null = null;

  constructor(private challengeService: ChallengeService) {
  }

  ngOnInit(): void {
    this.loadStatus();
  }

  private loadStatus() {
    this.error = null
    this.challengeService.status().subscribe(
      (status) => this.status = status,
      (error) => {
        this.error = error.error?.message ?? error.error ?? error
        console.error(error)
      }
    )
  }

  onScanSuccess(qr: string) {
    this.challengeService.handIn(qr).subscribe((success) => {
      if (success) this.loadStatus()
      else console.log("invalid code")
    })
  }
}
