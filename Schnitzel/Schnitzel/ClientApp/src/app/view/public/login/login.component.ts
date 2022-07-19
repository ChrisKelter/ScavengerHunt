import { Component, OnInit } from '@angular/core';
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {AuthenticationService} from "../../../authentication/authentication.service";
import {AuthRequest} from "../../../dto/authRequest";
import {Router} from "@angular/router";
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
  providers: [MessageService]
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup
  loginLoading: boolean = false
  constructor(formBuilder: FormBuilder, private authService: AuthenticationService, private router: Router, private messageService: MessageService) {
    this.loginForm = formBuilder.group({
      userName: [undefined, Validators.required],
      password: [undefined, Validators.required]
    });
  }

  ngOnInit(): void {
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

  private setMessage(severity: string, summary: string) {
    this.messageService.clear()
    this.messageService.add({severity, summary, closable: false})
  }
}
