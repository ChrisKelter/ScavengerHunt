import { Component, OnInit } from '@angular/core';
import {FormBuilder, FormGroup, Validators} from "@angular/forms";

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent implements OnInit {
  registerForm: FormGroup
  registerLoading: boolean = false
  subjects = [
    {
      name: 'Mathematik',
      id: '01'
    },
    {
      name: 'Informatik',
      id: '02'
    },
    {
      name: 'Physik',
      id: '03'
    },
    {
      name: 'Lehramt Mathematik, Informatik & Physik',
      id: '04'
    }
  ]

  constructor(formBuilder: FormBuilder) {
    this.registerForm = formBuilder.group({
      userName: [undefined, Validators.required],
      firstName: [undefined, Validators.required],
      lastName: [undefined, Validators.required],
      email: [undefined, Validators.email],
      subject: [undefined, Validators.required],
      password: [undefined, Validators.required],
      passwordC: [undefined, Validators.required]
    })
  }

  ngOnInit(): void {
  }

  doRegister(): void {
    this.registerLoading = true;
  }

}
