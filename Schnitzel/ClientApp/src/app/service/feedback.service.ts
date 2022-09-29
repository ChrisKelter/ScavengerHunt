import { Injectable } from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";

@Injectable({
  providedIn: 'root'
})
export class FeedbackService extends AbstractApiService {
  constructor(private apiService: ApiService) {
    super('/feedback');
  }

  submit(feedback: string) {
    return this.apiService.post(this.endpoint(), {feedback});
  }
}
