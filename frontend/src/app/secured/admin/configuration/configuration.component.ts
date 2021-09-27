import {Component, OnInit} from '@angular/core';
import {ConfigurationService} from "../../../service/configuration.service";
import {Configuration} from "../../../model/Configuration";
import {ConfirmationService, MessageService} from "primeng/api";

@Component({
  selector: 'app-configuration',
  templateUrl: './configuration.component.html',
  styleUrls: ['./configuration.component.scss'],
  providers: [MessageService, ConfirmationService],
})
export class ConfigurationComponent implements OnInit {
  config: Configuration | undefined;

  constructor(private configurationService: ConfigurationService, private messageService: MessageService) {
  }

  ngOnInit(): void {
    this.loadConfig();
  }

  private loadConfig() {
    this.configurationService.load().subscribe(config => {
      this.config = config
    }, error => this.messageService.add({severity: "error", summary: "Speichern fehlgeschlagen: " + error.error}))
  }

  save() {
    if (!this.config) return
    this.configurationService.save(this.config)
      .subscribe(config => {
          this.config = config
          this.messageService.add({severity: "success", summary: "Erfolgreich gespeichert"})
        },
        error => this.messageService.add({severity: "error", summary: "Speichern fehlgeschlagen: " + error.error}))
  }
}
