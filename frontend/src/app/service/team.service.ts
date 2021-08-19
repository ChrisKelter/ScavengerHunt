import {Injectable} from '@angular/core';
import {HttpClient} from "@angular/common/http";
import {Team} from "../model/Team";
import {Observable} from "rxjs";

@Injectable({
  providedIn: 'root'
})
export class TeamService {

  constructor(private http: HttpClient) {
  }

  create(name: string): Observable<Team> {
    const team = {
      name: name
    }

    return this.http.post<Team>("/api/team", name)
  }

  join(id: number): Observable<Team> {
    return this.http.put<Team>("/api/team", id)
  }

  leave(id: string): Observable<any> {
    return this.http.put('/api/team', id);
  }

  load(): Observable<Team> {
    return this.http.get<Team>('/api/team');
  }

}
