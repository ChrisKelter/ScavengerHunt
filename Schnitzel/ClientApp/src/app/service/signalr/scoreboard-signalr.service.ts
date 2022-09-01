import {Inject, Injectable} from '@angular/core';
import {ClientMethod, SignalrService} from "./signalr.service";
import {BehaviorSubject, Observable, Subject} from "rxjs";

interface IScoreboardSignalrService {
  readonly updated$: Observable<string>;
}

@Injectable({
  providedIn: 'root'
})
export class ScoreboardSignalrService extends SignalrService implements IScoreboardSignalrService {

  constructor(@Inject('BASE_URL') baseUrl: string) {
    super(baseUrl + 'hub/scoreboard');
    this.initiateConnection().catch(console.error);
  }

  private readonly updated: Subject<string> = new BehaviorSubject<string>('');
  public readonly updated$ = this.updated.asObservable();

  protected clientMethods: ClientMethod[] = [
    {
      name: 'Updated',
      method: (subjectId: string) => this.updated.next(subjectId),
    }
  ];
}
