import { Injectable } from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";
import {Observable} from "rxjs";
import {GameStatus} from "../dto/gameStatus";

@Injectable({
  providedIn: 'root'
})
export class GameService extends AbstractApiService {
  constructor(private apiService: ApiService) {
    super('/game');
  }

  public start(): Observable<any> {
    return this.apiService.post(this.endpoint('/start'), {});
  }

  public load(): Observable<GameStatus> {
    return this.apiService.get(this.endpoint());
  }

  public submit(code: string): Observable<any> {
    return this.apiService.post(this.endpoint(`/submit/${code}`), {});
  }
}
