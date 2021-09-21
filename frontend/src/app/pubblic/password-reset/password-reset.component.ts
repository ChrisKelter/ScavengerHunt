import {Component, OnInit} from '@angular/core';
import {ActivatedRoute, Router} from "@angular/router";
import {NgForm} from "@angular/forms";
import {AuthenticationService} from "../../service/authentication.service";
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-password-reset',
  providers: [MessageService],
  templateUrl: './password-reset.component.html',
  styleUrls: ['./password-reset.component.scss']
})
export class PasswordResetComponent implements OnInit {
  loading: boolean = false;
  private token = "";
  username = "sadasd";

  constructor(private route: ActivatedRoute, private authService: AuthenticationService, private router: Router, private messageService: MessageService) {
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(
      params => {
        this.token = params.token
        this.username = this.token.substr(0, this.token.lastIndexOf('.'))
      }
    )
  }

  resetPassword(form: NgForm) {
    const password = form.value.password
    const confirmPassword = form.value.confirmPassword
    console.log(password, confirmPassword, password!==confirmPassword)
    if (password !== confirmPassword) {
      this.setMessage('error', 'Passworter stimmen nicht überein')
      return
    }
    this.loading = true
    this.authService.resetPassword(this.token, this.username, password).subscribe(
      () => {
        this.loading = false;
        this.setMessage('success', 'Dein Passwort wurde zurückgesetzt. Du wirst zum Login weitergeleitet.')
        setTimeout(
          () => this.router.navigate(['login']),
          2000)

      },
      () => {
        this.loading = false;
        this.setMessage('error', 'Der Resetlink ist nicht (mehr) gültig')
      }
    )
  }

  private setMessage(severity: string, summary: string) {
    this.messageService.clear()
    this.messageService.add({severity, summary, closable: false})
  }

}
