import {Component, OnInit} from '@angular/core';
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {AuthenticationService, RegisterRequest} from "../../service/authentication.service";
import {Router} from "@angular/router";
import {SubjectService} from "../../service/subject.service";
import {Subject} from "../../model/Subject";
import {Message, MessageService} from "primeng/api";

@Component({
  selector: 'app-register',
  providers: [MessageService],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent implements OnInit {
  errorMsg:  Message[] = [];
  loading = false;
  subjects: Subject[] = [];
  formGroup: FormGroup;

  constructor(private authService: AuthenticationService,
              private subjectService: SubjectService,
              private messageService: MessageService,
              private formBuilder: FormBuilder,
              private router: Router) {
    this.formGroup = this.formBuilder.group({
      username: [undefined, Validators.required],
      firstName: [undefined, Validators.required],
      lastName: [undefined, Validators.required],
      password: [undefined, Validators.required],
      confirmPassword: [undefined, Validators.required],
      subject: [undefined, Validators.required],
      email: [undefined, Validators.email],
      mobile: [undefined, Validators.required]
    }, {
      validators: this.confirmPasswordValidator
    });
  }

  ngOnInit(): void {
    this.subjectService.loadAll().subscribe(
      value => this.subjects = value
    )
  }

  onSubmit() {
    this.errorMsg = [];
    this.loading = true
    let registerRequest = new RegisterRequest(
      this.formGroup.get('username')?.value,
      this.formGroup.get('password')?.value,
      this.formGroup.get('subject')?.value.id,
      this.formGroup.get('firstName')?.value,
      this.formGroup.get('lastName')?.value,
      this.formGroup.get('email')?.value,
      this.formGroup.get('mobile')?.value)
    this.authService.register(registerRequest).subscribe(user => {
        this.loading = false
        this.router.navigate(["login", {registeredUser:user.username}])
      }, () => {
        this.errorMsg = [{severity: 'error', summary: 'Benutzername bereits vergeben'}]
        this.loading = false
      })
  }

  confirmPasswordValidator(form: FormGroup) {

    if(form.get('password')?.value?.length < 6){
      // console.log("too short")
      form.controls['password'].setErrors({'passwordTooShort': true});
      return { passwordTooShort: true}
    }else{
      // console.log("not too short")
      form.controls['password'].setErrors({'passwordTooShort': false});
    }

    const condition = form.get('password')?.value !== form.get('confirmPassword')?.value;
    if (condition) {
      form.controls['password'].setErrors({'passwordsDoNotMatch': true});
      form.controls['confirmPassword'].setErrors({'passwordsDoNotMatch': true})
    } else {
      form.controls['password'].setErrors(null)
      form.controls['confirmPassword'].setErrors(null)
    }

    return condition ? { passwordsDoNotMatch: true} : null;
  }
}
