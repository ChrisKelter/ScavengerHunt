import {Component, OnInit} from '@angular/core';
import {TeamService} from "../../../service/team.service";
import {Team} from "../../../model/team";
import {TeamStatus} from "../../../model/teamStatus";

@Component({
  selector: 'app-finished',
  templateUrl: './finished.component.html',
  styleUrls: ['./finished.component.css']
})
export class FinishedComponent implements OnInit {
  team?: Team

  constructor(private teamService: TeamService) { }

  ngOnInit(): void {
    this.teamService.current().subscribe(t => this.team = t)
  }

  get isTeamFinished(): boolean {
    return this.team?.status === TeamStatus.Finished
  }

}
