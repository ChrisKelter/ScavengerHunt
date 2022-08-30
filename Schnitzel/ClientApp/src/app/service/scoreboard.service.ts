import {Injectable} from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";
import {DetailedScoreboardEntry, ScoreboardEntry} from "../dto/scoreboard";

@Injectable({
  providedIn: 'root'
})
export class ScoreboardService extends AbstractApiService {
  constructor(private apiService: ApiService) {
    super('/scoreboard');
  }

  getScoreboard() {
    return this.apiService.get<ScoreboardEntry[]>(this.endpoint());
  }

  getDetailedScoreboard(subjectId: string) {
    return this.apiService.get<DetailedScoreboardEntry[]>(this.endpoint("/" + subjectId));
  }

}
