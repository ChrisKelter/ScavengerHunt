import {Component, OnInit} from '@angular/core';
import {NgForm} from "@angular/forms";
import {AuthenticationService} from "../../service/authentication.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent implements OnInit {
  error: null | string = null;
  loading = false;

  constructor(private authService: AuthenticationService, private router: Router) {
  }

  ngOnInit(): void {
  }

  onSubmit(form: NgForm) {
    if (this.loading || form.invalid) return
    if (form.value.password !== form.value.confirmPassword) {
      this.error = "Passwörter stimmen nicht überein"
      return;
    }

    this.error = null
    this.loading = true
    this.authService.register(form.value.username, form.value.password).subscribe(() => {
        this.router.navigate(["login"])
      }, error => {
        console.error(error?.error?.message)
        this.error = error?.error?.message ?? error
        this.error = "Nutzer existiert bereits"
        this.loading = false
      },
      () => {
        console.log("complete")
        this.loading = false
      })
  }
}
