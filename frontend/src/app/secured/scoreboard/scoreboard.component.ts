import {Component, Input, OnInit} from '@angular/core';
import {ScoreboardService} from "../../service/scoreboard.service";
import {ScoreBoardEntry} from "../../model/ScoreBoardEntry";
import {AuthenticationService} from "../../service/authentication.service";
import {SubjectService} from "../../service/subject.service";
import {Subject} from "../../model/Subject";
import {TeamService} from "../../service/team.service";

@Component({
  selector: 'app-scoreboard',
  templateUrl: './scoreboard.component.html',
  styleUrls: ['./scoreboard.component.scss']
})
export class ScoreboardComponent implements OnInit {
  scoreBoard: ScoreBoardEntry[] = [];
  subjects: Subject[] | undefined;
  teamName: string | undefined;
  isAdmin = false;
  selectedSubject: Subject | undefined;
  scoreBoardLoading = false;

  @Input() showMenu = true;
  allowRefresh = false;

  constructor(private scoreboardService: ScoreboardService, private authService: AuthenticationService, private subjectService: SubjectService, private teamService: TeamService) {
  }

  ngOnInit(): void {
    this.loadSubjects();
    this.loadScoreboard();
    this.loadTeam();
  }

  private loadTeam() {
    this.teamService.load().subscribe(
      team => this.teamName = team.name,
      () => {
      }
    )
  }

  private loadSubjects() {
    this.authService.isAdmin().subscribe(
      isAdmin => {
        this.isAdmin = isAdmin
        if (isAdmin) {
          this.subjectService.loadAll().subscribe(
            subjects => this.subjects = subjects,
            () => {
            }
          )
        }
      }
    )
  }

  loadScoreboard() {
    this.scoreBoardLoading = true
    this.allowRefresh = false
    this.scoreboardService.load(this.selectedSubject?.id).subscribe(
      (scores => {
        scores.sort((a, b) => b.score - a.score)
        scores.forEach((entry, index) => {
          entry.place = index + 1
        })
        this.scoreBoard = scores;
        this.scoreBoardLoading = false;
        setTimeout(()=>this.allowRefresh = true, 5000)
      }),
      () => {
        this.scoreBoardLoading = false
        this.allowRefresh = true
      }
    )

  }
}
