import {Component, OnInit} from '@angular/core';
import {ChallengeService} from "../../service/challenge.service";
import {ChallengeStatus} from "../../model/ChallengeStatus";
import BarcodeFormat from "@zxing/library/esm/core/BarcodeFormat";

@Component({
  selector: 'app-challenge',
  templateUrl: './challenge.component.html',
  styleUrls: ['./challenge.component.scss']
})
export class ChallengeComponent implements OnInit {
  status: ChallengeStatus | null = null;
  isScanning = false;
  QR_CODE = BarcodeFormat.QR_CODE;

  constructor(private challengeService: ChallengeService) {
  }

  ngOnInit(): void {
    this.loadStatus();
  }

  private loadStatus() {
    this.challengeService.status().subscribe(
      (status) => this.status = status,
      (error) => console.error(error)
    )
  }

  onScanStart() {
    this.isScanning = true
  }

  onScanSuccess(qr: string) {
    console.log(qr)
    this.isScanning = false
    this.challengeService.handIn(qr).subscribe((success)=>{
      if(success) this.loadStatus()
      else console.log("invalid code")
    })
  }
}
