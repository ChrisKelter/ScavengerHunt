import {Component, OnInit} from '@angular/core';
import {NgForm} from "@angular/forms";
import {AuthenticationService} from "../../service/authentication.service";
import {Router} from "@angular/router";
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-login',
  providers: [MessageService],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  error: string | null = null;
  loading = false;
  passwordResetLoading = false;

  constructor(private authService: AuthenticationService,
              private messageService: MessageService,
              private router: Router) {
  }

  ngOnInit(): void {
    this.authService.isAuthorized().subscribe(auth => {
      if (auth) this.navigate();
    })
  }

  onSubmit(form: NgForm) {
    if (form.invalid || this.loading) return
    this.error = null
    this.loading = true
    this.authService.login(form.value.username, form.value.password).subscribe(() => {
      this.navigate()
    }, () => {
      this.setMessage('error', 'Benutzername oder Kennwort falsch')
      form.reset();
      this.loading = false
    })
  }

  private navigate(): Promise<boolean> {
    return this.router.navigate([""], {replaceUrl: true})
  }

  resetPassword(username: string) {
    if (username?.length > 0) {
      this.passwordResetLoading = true
      this.authService.requestPasswordReset(username).subscribe(
        () => {
          this.passwordResetLoading = false
          this.setMessage('info', 'Du erhältst in Kürze einen Link per Mail um dein Passwort zurückzusetzen ')
        },
        () => {
          this.passwordResetLoading = false;
          this.setMessage('error', 'Benutzername ist nicht vergeben')
        }
      )
    }else {
      this.setMessage('info', 'Gib deinen Benutzernamen ein um eine Mail zu erhalten')
    }
  }

  private setMessage(severity: string, summary: string) {
    this.messageService.clear()
    this.messageService.add({severity, summary, closable: false})
  }

}
