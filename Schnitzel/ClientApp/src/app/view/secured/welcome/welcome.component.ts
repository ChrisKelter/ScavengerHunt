import {Component, OnInit} from '@angular/core';
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Router} from "@angular/router";
import {TeamService} from "../../../service/team.service";
import {MessageService} from "primeng/api";

@Component({
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.scss'],
  providers: [MessageService]
})
export class WelcomeComponent implements OnInit {
  joinAction: boolean = false;
  createAction: boolean = false;
  joinForm: FormGroup;
  createForm: FormGroup;

  constructor(private teamService: TeamService,
              private formBuilder: FormBuilder,
              private router: Router,
              private messageService: MessageService) {
    this.joinForm = this.formBuilder.group({
      id: ["", Validators.required]
    });

    this.createForm = this.formBuilder.group({
      name: ["", Validators.required]
    });
  }

  ngOnInit(): void {
    this.navigateIfInTeam();
    console.log(this.router)
  }

  doJoin(): void {
    const id = this.joinForm.get('id')?.value;
    if (!id) return;

    this.joinAction = true;
    this.teamService.join(id).subscribe(
      () => this.navigateToLobby(),
      (e) => {
        this.setMessage(e.error)
        this.joinAction = false;
      }
    );
  }

  doCreate(): void {
    const name = this.createForm.get('name')?.value;
    if (!name) return;

    this.createAction = true;
    this.teamService.create(name).subscribe(
      () => this.navigateToLobby(),
      (e) => {
        this.setMessage(e.error)
        this.createAction = false
      }
    );
  }

  onScanSuccess(qr: string) {
    this.joinForm.get('id')?.setValue(qr);
    this.doJoin();
  }

  private navigateIfInTeam() {
    this.teamService.current().subscribe((team) => {
        if (!!team) {
          this.navigateToLobby()
        }
      },
      (e) => this.setMessage(e.error)
    )
  }

  private navigateToLobby() {
    console.info("Navigating to lobby", this.router);
    this.router.navigate(['/secured/challenge/lobby'], {replaceUrl: true}).catch(console.error);
  }

  private setMessage(summary: string, severity: string = 'error') {
    console.warn(severity, summary);
    this.messageService.clear()
    this.messageService.add({severity, summary, closable: false})
  }
}
