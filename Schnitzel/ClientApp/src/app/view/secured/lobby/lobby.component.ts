import {ChangeDetectorRef, Component, OnInit} from '@angular/core';
import {Router} from "@angular/router";
import {TeamService} from "../../../service/team.service";
import {Team} from "../../../model/team";
import {TeamSignalrService} from "../../../service/signalr/team-signalr.service";

@Component({
  selector: 'app-lobby',
  templateUrl: './lobby.component.html',
  styleUrls: ['./lobby.component.scss']
})
export class LobbyComponent implements OnInit {
  team?: Team;

  constructor(private router: Router,
              private teamService: TeamService,
              private teamSignalrService: TeamSignalrService,
              private ref: ChangeDetectorRef) {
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
      console.error
    );
  }

  doStart(): void {
    // TODO: start the game
  }

  doLeave(): void {
    this.teamService.leave().subscribe(() => {
        this.navigateHome()
      },
      console.error
    );
  }

  private loadTeam(): void {
    console.log("LobbyComponent: loadTeam, old:", this.team?.members);
    this.team = undefined;
    this.teamService.current().subscribe(team => {
      if (team == null) {
        this.navigateHome();
        return;
      }
      this.team = team;
      this.team.members = this.team.members.sort((a, b) => a.localeCompare(b));
      console.log("LobbyComponent: loadTeam done, new:", this.team?.members);
      // TODO: the view sometimes doesn't update??
      // this.ref.detectChanges();
    });
  }

  private navigateHome() {
    this.router.navigate(["/"]).catch(console.error);
  }

}
