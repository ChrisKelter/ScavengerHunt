import {Injectable} from '@angular/core';
import {HttpClient, HttpParams} from "@angular/common/http";
import {Observable} from "rxjs";
import {ScoreBoardEntry} from "../model/ScoreBoardEntry";

@Injectable({
  providedIn: 'root'
})
export class ScoreboardService {

  constructor(private http: HttpClient) {
  }

  load(subjectId: number | undefined): Observable<ScoreBoardEntry[]> {
    let params = new HttpParams()
    if (!!subjectId) {
      params = params.append("subjectId", subjectId)
    }

    return this.http.get<ScoreBoardEntry[]>("api/scoreboard", {params})
  }
}
