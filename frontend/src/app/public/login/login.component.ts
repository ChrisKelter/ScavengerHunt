import {Component, OnInit} from '@angular/core';
import {NgForm} from "@angular/forms";
import {AuthenticationService} from "../../service/authentication.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit{
  error: string | null = null;
  loading = false;

  constructor(private authService: AuthenticationService, private router: Router) {
  }

  ngOnInit(): void {
    this.authService.isAuthorized().subscribe(auth=> {
      if(auth) this.navigateToSecured();
    })
  }

  onSubmit(form: NgForm) {
    if (form.invalid || this.loading) return
    this.error = null
    this.loading = true
    this.authService.login(form.value.username, form.value.password).subscribe(() => {
      this.navigateToSecured()
    }, error => {
      this.error = "Username oder Passwort inkorrekt"
      this.loading = false
    })
  }

  private navigateToSecured() {
    this.router.navigate(["secured"], {replaceUrl: true})
  }
}
