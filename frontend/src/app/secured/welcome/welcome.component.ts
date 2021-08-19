import { Component, OnInit } from '@angular/core';
import {TeamService} from "../../service/team.service";
import {FormBuilder, FormGroup, Validators} from "@angular/forms";

@Component({
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.scss']
})
export class WelcomeComponent implements OnInit {
  joinAction: boolean = false;
  createAction: boolean = false;
  joinForm: FormGroup;
  createForm: FormGroup;

  constructor(private teamService: TeamService,
              private formBuilder: FormBuilder) {
    this.joinForm = this.formBuilder.group({
      id: [undefined, Validators.required]
    });

    this.createForm = this.formBuilder.group({
      name: [undefined, Validators.required]
    });
  }

  ngOnInit(): void {
  }

  doJoin(): void {
    this.joinAction = true;
    const id = this.joinForm.get('id')?.value;
    this.teamService.join(id).subscribe(
      success => {},
      error => {},
      () => { },
    );
  }

  doCreate(): void {
    this.createAction = true;
    const name = this.createForm.get('name')?.value;
    this.teamService.create(name).subscribe(
      success => {},
      error => {},
      () => {}
    );
  }

}
