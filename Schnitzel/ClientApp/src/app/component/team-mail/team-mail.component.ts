import {Component, Input, OnInit} from '@angular/core';
import { TeamService } from 'src/app/service/team.service';
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-team-mail',
  templateUrl: './team-mail.component.html',
  styleUrls: ['./team-mail.component.css'],
  providers: [MessageService]
})
export class TeamMailComponent {
  loading = false;
  @Input() teamId?: string;

  constructor(private teamService: TeamService, private messageService: MessageService) {
  }

  sendMessage(subject: string, message: string) {
    if (subject.length < 1 || message.length < 1 || !this.teamId) return;
    this.teamService.sendMessage(subject, message, this.teamId).subscribe(
      () => {
        this.loading = false;
        this.messageService.add({severity: 'success', summary: 'Nachricht gesendet'});
      },
      (error) => {
        this.loading = false;
        this.messageService.add({severity: 'error', summary: 'Nachricht konnte nicht gesendet werden', detail: error});
      }
    )
  }
}
