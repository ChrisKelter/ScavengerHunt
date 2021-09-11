import {Component, OnInit} from '@angular/core';
import {ActivatedRoute, Router} from "@angular/router";
import {NgForm} from "@angular/forms";
import {AuthenticationService} from "../../service/authentication.service";

@Component({
  selector: 'app-password-reset',
  templateUrl: './password-reset.component.html',
  styleUrls: ['./password-reset.component.scss']
})
export class PasswordResetComponent implements OnInit {
  loading: boolean = false;
  private token = "";
  username = "sadasd";

  constructor(private route: ActivatedRoute, private authService: AuthenticationService, private router: Router) {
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
    if (password != confirmPassword) {
      // todo show error
    }
    this.loading = true
    this.authService.resetPassword(this.token, this.username, password).subscribe(
      () => {
        this.loading = false;
        this.router.navigate(['login'])
      },
      () => {
        this.loading = false;
        // todo show error
      }
    )
  }
}
