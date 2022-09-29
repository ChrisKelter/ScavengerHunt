import {Component, OnInit, ViewChild} from '@angular/core';
import {FeedbackService} from "../../service/feedback.service";
import {MessageService} from "primeng/api";
import {Table} from "primeng/table";

@Component({
  selector: 'app-feedback',
  templateUrl: './feedback.component.html',
  styleUrls: ['./feedback.component.css'],
  providers: [MessageService]
})
export class FeedbackComponent {
  loading = false;

  constructor(private feedbackService: FeedbackService, private messageService: MessageService) {
  }

  submitFeedback(input: HTMLTextAreaElement) {
    if (input.value.length < 3) return;
    this.loading = true;
    this.feedbackService.submit(input.value).subscribe(() => {
      this.messageService.add({severity: 'success', summary: 'Gesendet', detail: 'Vielen Dank für dein Feedback!'});
      console.log(input.value);
      input.value = '';
      this.loading = false;
    }, err => {
      console.error(err)
      this.messageService.add({severity: 'error', summary: 'Fehler', detail: 'Fehler beim Senden des Feedbacks!'});
      this.loading = false;
    })

  }
}
