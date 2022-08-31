import { Component, OnInit } from '@angular/core';
import {MessageService} from "primeng/api";
import {Team} from "../../../model/team";
import {Router} from "@angular/router";
import {TeamService} from "../../../service/team.service";
import {TeamSignalrService} from "../../../service/signalr/team-signalr.service";
import {GameService} from "../../../service/game.service";

@Component({
  selector: 'app-lobby',
  templateUrl: './lobby.component.html',
  styleUrls: ['./lobby.component.css'],
  providers: [MessageService]
})
export class LobbyComponent implements OnInit {
  team?: Team;

  constructor(private router: Router,
              private teamService: TeamService,
              private teamSignalrService: TeamSignalrService,
              private messageService: MessageService,
              private gameService: GameService) {
  }

  ngOnInit(): void {
    this.loadTeam();

    this.teamService.joinHub().subscribe(() => {
        console.log("LobbyComponent: joined Hub");
        this.teamSignalrService.membershipChanged$.subscribe(() => {
          this.loadTeam();
        });

        this.teamSignalrService.statusChanged$.subscribe(() => {
          this.router.navigate(['/game/searching']).then()
        })
      },
      (e) => this.setMessage(e.error)
    );
  }

  doStart(): void {
    this.gameService.start().subscribe(
      _ =>  {},
      _ => this.messageService.add({severity: 'error', summary: 'Spiel konnte nicht gestartet werden...'})
    )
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
