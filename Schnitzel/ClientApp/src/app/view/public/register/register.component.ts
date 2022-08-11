import { Component, OnInit } from '@angular/core';
import {AbstractControlOptions, FormBuilder, FormGroup, Validators} from "@angular/forms";
import {User} from "../../../model/user";
import {UserService} from "../../../service/user.service";
import {Message} from "primeng/api";
import {CustomValidators} from "../../../util/CustomValidators";
import {Router} from "@angular/router";

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  errorMessages: Message[] = [];
  registerForm: FormGroup
  registerLoading: boolean = false
  // Strong password strength regarding primeng doc
  private passwordStrength = new RegExp("^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.{8,})");

  constructor(formBuilder: FormBuilder, private userService: UserService, private router: Router) {
    const controlOptions: AbstractControlOptions = {
      validators: CustomValidators.passwordConfirming()
    }

    this.registerForm = formBuilder.group({
      userName: [undefined, [Validators.required], [CustomValidators.usernameNotTaken(this.userService)]],
      firstName: [undefined, Validators.required],
      lastName: [undefined, Validators.required],
      email: [undefined, [Validators.required, Validators.email]],
      password: [undefined, [Validators.required, Validators.pattern(this.passwordStrength)]],
      passwordConfirm: [undefined, Validators.required]
    }, controlOptions)
  }

  doRegister(): void {
    this.errorMessages = [];
    this.registerLoading = true;
    this.registerForm.disable()
    const user: User = this.registerForm.getRawValue()
    user.id = 'new-id'

    this.userService.registration(user).subscribe(
      () => {
        this.errorMessages = [{severity:'success', summary: 'Registierung erfolgreich!', detail: 'Sie sollten eine Email mit einem Bestätigungslink erhalten haben, um Ihr Konto zu aktivieren.'}]
        this.registerLoading = false
      },
      () => {
        this.errorMessages = [{severity:'error', summary:'Error', detail:'Failed to create a new account. Please try again.'}];
        this.registerForm.enable()
        this.registerForm.reset()
        this.registerLoading = false
      }
    )
  }

}
