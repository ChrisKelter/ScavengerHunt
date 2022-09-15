import { Component, OnInit } from '@angular/core';
import {FormBuilder, FormGroup, FormGroupName} from "@angular/forms";
import {ConfirmationService, MessageService} from "primeng/api";
import {ConfigurationService} from "../../../service/configuration.service";

@Component({
  selector: 'app-configuration-management',
  templateUrl: './configuration-management.component.html',
  styleUrls: ['./configuration-management.component.css'],
  providers: [MessageService]
})
export class ConfigurationManagementComponent implements OnInit {
  configForm: FormGroup;
  lastUpdated: any;

  constructor(formBuilder: FormBuilder,
              private configService: ConfigurationService,
              private messageService: MessageService) {
    this.configForm = formBuilder.group({
      active: [undefined],
      minPoints: [undefined],
      maxPoints: [undefined],
      maxPlayers: [undefined],
      differencePoints: [undefined],
      inactiveChallengeText: [undefined],
    })
  }

  ngOnInit(): void {
    this.configService.load().subscribe(c => {
      this.configForm.patchValue(c);
      this.lastUpdated = c.updateObjectDateTime;
    });
  }

  doSaveConfig(): void {
    const newConfig = this.configForm.getRawValue();
    this.configService.update(newConfig).subscribe(
      c => {
        this.configForm.patchValue(c)
        this.lastUpdated = c.updateObjectDateTime;
        this.messageService.add({severity:'success', summary: 'Config updated'})
      },
      _ => {
        this.messageService.add({severity: 'error', summary: 'Failed to save config'})
      }
    )
  }

}
