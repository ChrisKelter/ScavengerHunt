import {Injectable} from '@angular/core';
import {Subject} from "rxjs";
import {ChallengeStatus} from "../model/ChallengeStatus";

@Injectable({
  providedIn: 'root'
})
export class ChallengeDataRouteService {
  private currentPlaceSource =  new Subject<ChallengeStatus>();
  private sendParentSource = new Subject<boolean>();
  constructor() { }

  get notifyParent$() {
    return this.sendParentSource.asObservable();
  }

  get challengeStatus$() {
    return this.currentPlaceSource.asObservable();
  }

  addChallengeStatus(status: ChallengeStatus) {
    this.currentPlaceSource.next(status);
  }

  sendParentNotification() {
    this.sendParentSource.next(true);
  }
}
