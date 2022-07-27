import { Injectable } from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";
import {Observable} from "rxjs";
import {User} from "../model/user";
import {Team} from "../model/team";

@Injectable({
  providedIn: 'root'
})
export class TeamService extends AbstractApiService {

  constructor(private apiService: ApiService) {
    super('/team');
  }

  public current(): Observable<Team> {
    return this.apiService.get<Team>(this.endpoint());
  }

  public create(name:string): Observable<Team> {
    return this.apiService.post<Team>(this.endpoint(), {name});
  }

  public join(accessCode:string): Observable<Team> {
    return this.apiService.put<Team>(this.endpoint(), {accessCode});
  }

  public leave(): Observable<boolean> {
    return this.apiService.delete<boolean>(this.endpoint());
  }
}
