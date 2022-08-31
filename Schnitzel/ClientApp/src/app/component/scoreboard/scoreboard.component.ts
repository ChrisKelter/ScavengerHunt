import {Component, Input, OnInit} from '@angular/core';
import {Team} from "../../model/team";
import {ScoreboardSignalrService} from "../../service/signalr/scoreboard-signalr.service";
import {ScoreboardService} from "../../service/scoreboard.service";
import {ScoreboardEntry} from "../../dto/scoreboard";

@Component({
  selector: 'app-scoreboard',
  templateUrl: './scoreboard.component.html',
  styleUrls: ['./scoreboard.component.css']
})
export class ScoreboardComponent implements OnInit {

  @Input() team!: Team;
  scoreboard: ScoreboardEntry[] = [];

  constructor(private hub: ScoreboardSignalrService, private service: ScoreboardService) {
  }

  ngOnInit(): void {
    this.hub.updated$.subscribe((subjectId: string) => {
      console.log("updated: " + subjectId);
      this.loadScoreboard();
    })
  }

  private loadScoreboard() {
    this.service.getScoreboard().subscribe((scoreboard: ScoreboardEntry[]) => {
      this.scoreboard = scoreboard;
    });
  }
}
