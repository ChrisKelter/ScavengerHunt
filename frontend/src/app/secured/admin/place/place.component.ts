import {Component, OnInit} from '@angular/core';
import {Place} from "../../../model/Place";
import {PlaceService} from "../../../service/place.service";
import {Table} from "primeng/table";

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
  private clonedPlaces: { [id: number]: Place; } = {};


  ngOnInit(): void {
    this.loading = true
    this.placeService.loadAll().subscribe(
      result => this.places = result,
      error => console.error(error),
      () => this.loading = false)
  }

  onRowEditSave(place: Place, ri: number) {
    this.placeService.save(place).subscribe(success => {
      this.places[ri] = success
      delete this.clonedPlaces[place.id]
    }, (error) => {
      delete this.clonedPlaces[place.id]
      if (place.id < 0) this.removePlace(place)
      else this.places[ri] = place
    })
  }

  onRowEditInit(place: Place, ri: number) {
    this.clonedPlaces[place.id] = place
  }

  onRowEditCancel(place: Place, ri: number) {
    if (place.id < 0) this.removePlace(place)
    else this.places[ri] = this.clonedPlaces[place.id]
  }

  addRow(dt: Table) {
    let place = new Place(-Math.random());
    dt.value.push(place)
    dt.initRowEdit(place)
    this.onRowEditInit(place, dt.value.length)
  }

  onDelete(place: Place) {
    this.placeService.delete(place.id).subscribe(
      () => this.removePlace(place)
    )
  }

  private removePlace(place: Place) {
    this.places = this.places.filter(p => p !== place)
  }
}
