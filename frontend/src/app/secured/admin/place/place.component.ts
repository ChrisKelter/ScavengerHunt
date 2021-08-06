import {Component, OnInit} from '@angular/core';
import {Place} from "../../../model/Place";
import {PlaceService} from "../../../service/place.service";

@Component({
  selector: 'app-places',
  templateUrl: './place.component.html',
  styleUrls: ['./place.component.scss']
})
export class PlaceComponent implements OnInit {
  loading: boolean = false;

  constructor(private placeService: PlaceService) {
  }

  places: Place[] = []

  ngOnInit(): void {
    this.loading = true
    this.placeService.loadAll().subscribe(
      result => this.places = result,
      error => console.error(error),
      () => this.loading = false)
  }

}
