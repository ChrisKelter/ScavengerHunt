import { Component, OnInit } from '@angular/core';
import {AbstractControlOptions, FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Message} from "primeng/api";
import {CustomValidators} from "../../../util/CustomValidators";
import {UserService} from "../../../service/user.service";
import {PasswordRestRequest} from "../../../dto/passwordRestRequest";
import {ActivatedRoute, Router} from "@angular/router";

@Component({
  selector: 'app-password-reset',
  templateUrl: './password-reset.component.html',
  styleUrls: ['./password-reset.component.css']
})
export class PasswordResetComponent implements OnInit {
  resetPasswordTokenForm: FormGroup;
  resetPasswordForm: FormGroup;
  requestUserId?: string | null;
  requestToken?: string | null;
  errorMessages: Message[] = [];
  loading = false
  views = {
    requestToken: false,
    resetPassword: false
  }

  constructor(formBuilder: FormBuilder, private userService: UserService, private router: Router, private route: ActivatedRoute) {
    const passwordStrength = new RegExp("^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.{8,})");
    this.resetPasswordTokenForm = formBuilder.group({
      userName: [undefined, Validators.required]
    });

    const controlOptions: AbstractControlOptions = {
      validators: CustomValidators.passwordConfirming()
    }

    this.resetPasswordForm = formBuilder.group({
      password: [undefined, [Validators.required, Validators.pattern(passwordStrength)]],
      passwordConfirm: [undefined]
    }, controlOptions)
  }

  ngOnInit(): void {
    this.requestUserId = this.route.snapshot.paramMap.get('id');
    this.requestToken = this.route.snapshot.paramMap.get('token');

    if (this.requestToken && this.requestUserId) {
      this.views.resetPassword = true;
    } else {
      this.views.requestToken = true;
    }
  }

  doSendResetRequest(): void {
    this.userService.passwordResetToken(this.resetPasswordTokenForm.getRawValue()).subscribe();
    this.errorMessages = [{severity: 'success', summary: 'Password reset', detail: 'A email with further instructions should have been sent. Please check your mailbox.'}];
  }

  doResetPassword(): void {
    this.errorMessages = [];
    this.loading = true

    const passwordResetRequest: PasswordRestRequest = {
      userId: this.requestUserId!,
      token: this.requestToken!,
      password: this.resetPasswordForm.get('password')?.value
    }

    this.userService.passwordRest(passwordResetRequest).subscribe(
      () => {
        this.loading = false
        this.router.navigate(['/login'],{ queryParams: { password_reset: 'true' }, queryParamsHandling: 'merge' }).then()
      },
      () => {
        this.loading = false
        this.errorMessages = [{severity: 'error', summary: 'Password reset', detail: 'Failed to reset the password. Please try again.'}];
      }
    )
  }

}
