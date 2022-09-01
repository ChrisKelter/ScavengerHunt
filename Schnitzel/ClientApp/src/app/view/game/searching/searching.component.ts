import { Component, OnInit } from '@angular/core';
import {GameService} from "../../../service/game.service";
import {GameStatus} from "../../../dto/gameStatus";
import {MessageService} from "primeng/api";
import {TeamService} from "../../../service/team.service";
import {TeamSignalrService} from "../../../service/signalr/team-signalr.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-searching',
  templateUrl: './searching.component.html',
  styleUrls: ['./searching.component.css'],
  providers: [MessageService]
})
export class SearchingComponent implements OnInit {
  gameStatus?: GameStatus
  constructor(private gameService: GameService,
              private teamService: TeamService,
              private teamSignalrService: TeamSignalrService,
              private router: Router,
              private messageService: MessageService) { }

  ngOnInit(): void {
    this.loadGame()
    this.fetchFoundPlaces()
  }

  private fetchFoundPlaces(): void {
    this.teamService.joinHub().subscribe(() => {
        console.log("SearingComponent: joined Hub");
        this.teamSignalrService.locationFound$.subscribe(() => {
          this.loadGame()
        });

        this.teamSignalrService.statusChanged$.subscribe(() => {
          this.router.navigate(['/game/finished']).then()
        })

      },
      (e) => this.messageService.add({severity: 'error', summary: e.error})
    );
  }

  loadGame(): void {
    this.gameService.load().subscribe(g => {
      this.gameStatus = g
    })
  }

  onScanSuccess(qr: string) {
    this.gameService.submit(qr).subscribe(
      _ => this.messageService.add({severity: 'success', summary: 'Ort erfolgreich gescannt.', life: 3000 }),
      _ => this.messageService.add({severity: 'error', summary: 'Ort bereits gescannt', life: 3000 })
    )
  }

}
