import {Component, OnInit} from '@angular/core';
import {ScoreboardSignalrService} from "../../service/signalr/scoreboard-signalr.service";
import {ScoreboardService} from "../../service/scoreboard.service";
import {DetailedScoreboardEntry} from "../../dto/scoreboard";
import {Subject} from "../../model/subject";
import {SubjectService} from "../../service/subject.service";
import {Observable} from "rxjs";

@Component({
  selector: 'app-scoreboard-admin',
  templateUrl: './scoreboard-admin.component.html',
  styleUrls: ['./scoreboard-admin.component.css']
})
export class ScoreboardAdminComponent implements OnInit {

  scoreboard: DetailedScoreboardEntry[] = [];
  subject?: Subject
  teamInfo?: DetailedScoreboardEntry;
  subjects$: Observable<Subject[]> = this.subjectService.loadAll();
  teamInfoDialog = false;

  constructor(private hub: ScoreboardSignalrService, private service: ScoreboardService, private subjectService: SubjectService) {
  }

  ngOnInit(): void {
    this.hub.updated$.subscribe((subjectId: string) => {
      console.log("updated: " + subjectId);
    })
  }

  loadScoreboard(subjectId:string) {
    this.service.getDetailedScoreboard(subjectId).subscribe((scoreboard: DetailedScoreboardEntry[]) => {
      this.scoreboard = scoreboard;
    });
  }

  openDialog(entry:DetailedScoreboardEntry) {
    this.teamInfo = entry;
    this.teamInfoDialog = true
  }
}
