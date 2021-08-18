import {Component, OnInit} from '@angular/core';
import {NgForm} from "@angular/forms";
import {AuthenticationService, RegisterRequest} from "../../service/authentication.service";
import {Router} from "@angular/router";
import {SubjectService} from "../../service/subject.service";
import {Subject} from "../../model/Subject";

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent implements OnInit {
  error: null | string = null;
  loading = false;
  subjects: Subject[] = [];

  constructor(private authService: AuthenticationService, private subjectService: SubjectService, private router: Router) {
  }

  ngOnInit(): void {
    this.subjectService.loadAll().subscribe(
      value => this.subjects = value
    )
  }

  onSubmit(form: NgForm) {
    if (this.loading || form.invalid) return
    if (form.value.password !== form.value.confirmPassword) {
      this.error = "Passwörter stimmen nicht überein";
      return;
    }
    if (!form.value.subject?.id) {
      this.error = "Studienrichtung benötigt";
      return;
    }

    this.error = null
    this.loading = true
    let registerRequest = new RegisterRequest(form.value.username, form.value.password, form.value.subject.id);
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
