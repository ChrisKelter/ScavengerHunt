import {Component, OnInit} from '@angular/core';
import {NgForm} from "@angular/forms";
import {AuthenticationService, RegisterRequest} from "../../service/authentication.service";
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
      this.error = "Passwörter stimmen nicht überein";
      return;
    }
    if (!form.value.subjectId) {
      this.error = "Studienrichtung benötigt";
      return;
    }

    this.error = null
    this.loading = true
    let registerRequest = new RegisterRequest(form.value.username, form.value.password, form.value.subjectId);
    this.authService.register(registerRequest).subscribe(() => {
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
