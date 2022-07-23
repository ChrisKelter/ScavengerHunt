import { Component, OnInit } from '@angular/core';
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {AuthenticationService} from "../../../authentication/authentication.service";
import {AuthRequest} from "../../../dto/authRequest";
import {ActivatedRoute, Router} from "@angular/router";
import {Message, MessageService} from "primeng/api";

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup
  loginLoading: boolean = false
  messages: Message[] = []
  constructor(formBuilder: FormBuilder, private authService: AuthenticationService, private router: Router, private route: ActivatedRoute) {
    this.loginForm = formBuilder.group({
      userName: [undefined, Validators.required],
      password: [undefined, Validators.required]
    });
  }

  ngOnInit(): void {
    if (this.route.snapshot.queryParamMap.has('email_confirm')) {
      this.setMessage('success', 'Email-Adresse bestätigt', 'Ihre Email-Adresse wurde erfolgreich bestätigt. Sie können sich nun anmelden.')
    } else if (this.route.snapshot.queryParamMap.has('password_reset')) {
      this.setMessage('success', 'Kennwort zurückgesetzt', 'Ihr Kennwort wurde erfolgreich geändert. Sie können sich nun mit Ihrem neuen Kennwort anmelden.')
    }
  }

  doLogin(): void {
    this.loginLoading = true
    const userName = this.loginForm.get('userName')?.value
    const password = this.loginForm.get('password')?.value
    const authRequest: AuthRequest = {
      username: userName,
      password
    }


    this.loginLoading = true
    this.authService.login(authRequest).subscribe(
      r => this.navigate(),
      e => {
        this.setMessage('error', 'Benutzername und/oder Kennwort falsch')
        this.loginLoading = false
      }
    )
  }

  private navigate(): Promise<boolean> {
    return this.router.navigate([""], {replaceUrl: true})
  }

  private setMessage(severity: string, summary: string, detail?: string) {
    this.messages = [{severity, summary, closable: false, detail}]
  }
}
