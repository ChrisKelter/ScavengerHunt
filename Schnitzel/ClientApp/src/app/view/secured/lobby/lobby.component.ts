import {Component, OnInit} from '@angular/core';
import {Router} from "@angular/router";
import {TeamService} from "../../../service/team.service";
import {Team} from "../../../model/team";
import {TeamSignalrService} from "../../../service/signalr/team-signalr.service";
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-lobby',
  templateUrl: './lobby.component.html',
  styleUrls: ['./lobby.component.scss'],
  providers: [MessageService]
})
export class LobbyComponent implements OnInit {
  team?: Team;

  constructor(private router: Router,
              private teamService: TeamService,
              private teamSignalrService: TeamSignalrService,
              private messageService: MessageService) {
  }

  ngOnInit(): void {
    console.log("LobbyComponent: ngOnInit");
    this.loadTeam();

    this.teamService.joinHub().subscribe(() => {
        console.log("LobbyComponent: joined Hub");
        this.teamSignalrService.membershipChanged$.subscribe(() => {
          this.loadTeam();
        });
      },
      (e) => this.setMessage(e.error)
    );
  }

  doStart(): void {
    // TODO: start the game
  }

  doLeave(): void {
    this.teamService.leave().subscribe(() => {
        this.navigateHome()
      },
      (e) => this.setMessage(e.error)
    );
  }

  private loadTeam(): void {
    this.teamService.current().subscribe(team => {
      if (team == null) {
        this.navigateHome();
        return;
      }
      this.team = team;
      this.team.members = this.team.members.sort((a, b) => a.localeCompare(b));
      // TODO: the view sometimes doesn't update??
    });
  }

  private navigateHome() {
    this.router.navigate(["/"]).catch(console.error);
  }

  private setMessage(summary: string, severity: string = 'error') {
    console.warn(severity, summary);
    this.messageService.clear()
    this.messageService.add({severity, summary, closable: false})
  }

}
