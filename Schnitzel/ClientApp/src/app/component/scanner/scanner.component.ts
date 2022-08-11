import {Component, EventEmitter, Input, Output} from '@angular/core';
import BarcodeFormat from "@zxing/library/esm/core/BarcodeFormat";

@Component({
  selector: 'app-scanner',
  templateUrl: './scanner.component.html',
  styleUrls: ['./scanner.component.scss']
})
export class ScannerComponent {
  isScanning = false;
  formats = [BarcodeFormat.QR_CODE];
  @Input() header = "";
  @Output() scanSuccess: EventEmitter<string> = new EventEmitter<string>()


  start(): void {
    this.isScanning = true;
  }

  scanned(code: string) {
    this.isScanning = false
    this.scanSuccess.emit(code)
  }
}



