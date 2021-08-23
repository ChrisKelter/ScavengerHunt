import { Component, OnInit } from '@angular/core';
import {TeamService} from "../../service/team.service";
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Router} from "@angular/router";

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
              private formBuilder: FormBuilder,
              private router: Router) {
    this.joinForm = this.formBuilder.group({
      id: [undefined, Validators.required]
    });

    this.createForm = this.formBuilder.group({
      name: [undefined, Validators.required]
    });
  }

  ngOnInit(): void {
    // TODO: redirect to challenge component if already in a team
    // TODO: fix popup with mobile keyboard
  }

  doJoin(): void {
    this.joinAction = true;
    const id = this.joinForm.get('id')?.value;
    this.teamService.join(id).subscribe(
      () => {this.router.navigate(['/secured/challenge/lobby'])},
      () => {}
    );
  }

  doCreate(): void {
    this.createAction = true;
    const name = this.createForm.get('name')?.value;
    this.teamService.create(name).subscribe(
      () => {this.router.navigate(['/secured/challenge/lobby'])},
      () => {}
    );
  }

  onScanSuccess(qr: string) {
    this.joinForm.get('id')?.setValue(qr);
    this.doJoin();
  }

}
