import {Component, OnInit} from '@angular/core';
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Router} from "@angular/router";
import {TeamService} from "../../../service/team.service";
import {MessageService} from "primeng/api";
import {ConfigurationService} from "../../../service/configuration.service";
import {Configuration} from "../../../model/configuration";
import {DomSanitizer} from "@angular/platform-browser";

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
  config?: Configuration;

  constructor(private teamService: TeamService,
              private formBuilder: FormBuilder,
              private router: Router,
              private messageService: MessageService,
              private configService: ConfigurationService,
              private sanitizer: DomSanitizer) {
    this.joinForm = this.formBuilder.group({
      id: ["", Validators.required]
    });

    this.createForm = this.formBuilder.group({
      name: ["", Validators.required]
    });
  }

  ngOnInit(): void {
    this.navigateIfInTeam();
    this.configService.load().subscribe(c => this.config = c);
  }

  public get inactiveText() {
    if (!this.config?.inactiveChallengeText)
      return this.sanitizer.bypassSecurityTrustHtml("");
    return this.sanitizer.bypassSecurityTrustHtml(this.config?.inactiveChallengeText);
  }

  doJoin(): void {
    const id = this.joinForm.get('id')?.value;
    if (!id) return;

    this.joinAction = true;
    this.teamService.join(id).subscribe(
      () => this.navigateToGame(),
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
      () => this.navigateToGame(),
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
          this.navigateToGame()
        }
      },
      (e) => this.setMessage(e.error)
    )
  }

  private navigateToGame() {
    this.router.navigate(['/game'], {replaceUrl: true}).catch(console.error);
  }

  private setMessage(summary: string, severity: string = 'error') {
    console.warn(severity, summary);
    this.messageService.clear()
    this.messageService.add({severity, summary, closable: false})
  }
}
