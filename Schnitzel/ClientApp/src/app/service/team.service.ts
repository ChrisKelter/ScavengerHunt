import {Injectable} from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";
import {Observable} from "rxjs";
import {Team} from "../model/team";
import {TeamSignalrService} from "./signalr/team-signalr.service";
import {filter, map, mergeAll} from "rxjs/operators";

@Injectable({
  providedIn: 'root'
})
export class TeamService extends AbstractApiService {
  constructor(private apiService: ApiService, private signalrService: TeamSignalrService) {
    super('/team');
  }

  public current(): Observable<Team> {
    return this.apiService.get<Team>(this.endpoint());
  }

  public create(name: string): Observable<Team> {
    return this.apiService.post<Team>(this.endpoint(), {name});
  }

  public join(accessCode: string): Observable<Team> {
    return this.apiService.put<Team>(this.endpoint(), {accessCode});
  }

  public leave(): Observable<boolean> {
    return this.apiService.delete<boolean>(this.endpoint());
  }

  sendMessage(subject: string, message: string, teamId: string): Observable<void> {
    return this.apiService.post<void>(this.endpoint(`/message`), {subject, message, teamId});
  }

  public joinHub(): Observable<any> {
    return this.signalrService.connectionId$.pipe(
      filter(id => id != ""),
      map((connectionId: string) => {
        return this.apiService.post(this.endpoint(`/hub/${connectionId}`), {})
      }),
      mergeAll()
    );
  }
}
