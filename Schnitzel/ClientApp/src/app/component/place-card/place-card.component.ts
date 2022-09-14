import {Component, Input} from '@angular/core';
import {FoundPlace} from "../../dto/gameStatus";

@Component({
  selector: 'app-place-card',
  templateUrl: './place-card.component.html',
  styleUrls: ['./place-card.component.css']
})
export class PlaceCardComponent {
  @Input() places?: FoundPlace[]
  @Input() icon: string = "pi pi-map"

  constructor() { }

}
