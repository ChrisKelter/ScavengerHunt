import {Inject, Injectable} from '@angular/core';
import {Observable, Subject} from "rxjs";
import {ClientMethod, SignalrService} from "./signalr.service";

interface ITeamSignalrService {
  readonly membershipChanged$: Observable<void>;
  readonly locationFound$: Observable<void>;
}

@Injectable({
  providedIn: 'root'
})
export class TeamSignalrService extends SignalrService implements ITeamSignalrService {

  constructor(@Inject('BASE_URL') baseUrl: string) {
    super(baseUrl + 'hub/team');
    this.initiateConnection().catch(console.error);
  }

  private readonly membershipChanged: Subject<void> = new Subject<void>();
  private readonly locationFound: Subject<void> = new Subject<void>();

  public readonly membershipChanged$ = this.membershipChanged.asObservable();
  public readonly locationFound$ = this.locationFound.asObservable();

  protected clientMethods: ClientMethod[] = [
    {
      name: 'MembershipChanged',
      method: () => this.membershipChanged.next(),
    },
    {
      name: 'LocationFound',
      method: () => this.locationFound.next(),
    }
  ];
}
