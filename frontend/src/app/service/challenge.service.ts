import {Injectable} from '@angular/core';
import {HttpClient} from "@angular/common/http";
import {Observable} from "rxjs";
import {ChallengeStatus} from "../model/ChallengeStatus";

@Injectable({
  providedIn: 'root'
})
export class ChallengeService {

  constructor(private http: HttpClient) {
  }

  status(): Observable<ChallengeStatus> {
    return this.http.get<ChallengeStatus>("api/challenge")
  }

  handIn(qr: string): Observable<boolean> {
    return this.http.post<boolean>("api/challenge", {qr})
  }

  start(): Observable<ChallengeStatus> {
    return this.http.put<ChallengeStatus>('api/challenge/start', null);
  }

  quit(): Observable<ChallengeStatus> {
    return this.http.put<ChallengeStatus>('api/challenge/quit', null);
  }
}
