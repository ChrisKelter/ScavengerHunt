import {Component, Input, OnInit} from '@angular/core';
import {PlaceCaptureDto, PlaceDto} from "../../dto/gameStatus";

@Component({
  selector: 'app-place-card',
  templateUrl: './place-card.component.html',
  styleUrls: ['./place-card.component.css']
})
export class PlaceCardComponent implements OnInit {
  @Input() places?: PlaceDto[] | PlaceCaptureDto[]
  @Input() icon: string = "pi pi-map"

  constructor() { }

  ngOnInit(): void {
  }

}
