import {Component, OnInit} from '@angular/core';
import {TeamService} from "../../service/team.service";
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Router} from "@angular/router";
import {HttpStatusCode} from "@angular/common/http";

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
  isActivated = false;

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
    this.navigateIfInTeam();
  }

  private navigateIfInTeam() {
    this.teamService.load().subscribe((team) => {
      if (!!team) {
        this.navigateToLobby()
      }
    }, (error => {
      this.isActivated = error.status !== HttpStatusCode.Conflict
    }))
  }

  doJoin(): void {
    const id = this.joinForm.get('id')?.value;
    if(!id) return;

    this.joinAction = true;
    this.teamService.join(id).subscribe(
      () => {this.navigateToLobby()},
      () => {this.joinAction = false}
    );
  }

  doCreate(): void {
    const name = this.createForm.get('name')?.value;
    if(!name) return;

    this.createAction = true;
    this.teamService.create(name).subscribe(
      () => {this.navigateToLobby();},
      () => {this.createAction = false}
    );
  }

  private navigateToLobby() {
    this.router.navigate(['/secured/challenge/lobby'], {replaceUrl: true})
  }

  onScanSuccess(qr: string) {
    this.joinForm.get('id')?.setValue(qr);
    this.doJoin();
  }

}
