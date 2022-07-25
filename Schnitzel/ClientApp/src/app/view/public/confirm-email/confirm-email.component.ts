import { Component, OnInit } from '@angular/core';
import {ConfirmEmailRequest} from "../../../dto/confirmEmailRequest";
import {Message} from "primeng/api";
import {ActivatedRoute, Router} from "@angular/router";
import {UserService} from "../../../service/user.service";

@Component({
  selector: 'app-confirm-email',
  templateUrl: './confirm-email.component.html',
  styleUrls: ['./confirm-email.component.css']
})
export class ConfirmEmailComponent implements OnInit {
  constructor(private route: ActivatedRoute, private userService: UserService, private router: Router) { }
  token?: string | null;
  userId?: string | null;
  errorMessages: Message[] = [];
  loading: boolean = true

  ngOnInit(): void {
    const requestUserId = this.route.snapshot.paramMap.get('id');
    const requestToken = this.route.snapshot.paramMap.get('token');

    if (requestUserId && requestToken) {
      const request: ConfirmEmailRequest = {
        userId: requestUserId,
        token: requestToken
      }
      this.userService.confirmEmail(request).subscribe(
        () =>  {
          this.loading = false
          this.router.navigate(['/login'],{ queryParams: { email_confirm: 'true' }, queryParamsHandling: 'merge' }).then()
        },
        () => {
          this.loading = false
          this.errorMessages = [{severity: 'error', summary: 'Confirm email', detail: 'Your email address could not be confirmed. Please contact support.'}]
        }
      )
    }
  }

}
