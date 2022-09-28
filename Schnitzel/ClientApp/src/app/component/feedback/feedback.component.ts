import {Component, OnInit} from '@angular/core';
import {FeedbackService} from "../../service/feedback.service";
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-feedback',
  templateUrl: './feedback.component.html',
  styleUrls: ['./feedback.component.css'],
  providers: [MessageService]
})
export class FeedbackComponent {
  private loading = false;

  constructor(private feedbackService: FeedbackService, private messageService: MessageService) {
  }

  submitFeedback(value: string) {
    if (value.length < 1) return;
    this.loading = true;
    this.feedbackService.submit(value).subscribe(() => {
      this.messageService.add({severity: 'success', summary: 'Gesendet', detail: 'Vielen Dank für dein Feedback!'});
      this.loading = false;
    }, err => {
      console.error(err)
      this.messageService.add({severity: 'error', summary: 'Fehler', detail: 'Fehler beim Senden des Feedbacks!'});
      this.loading = false;
    })

  }
}
