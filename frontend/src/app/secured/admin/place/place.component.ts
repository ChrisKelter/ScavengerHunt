import {Component, OnInit, ViewChild} from '@angular/core';
import {Place} from "../../../model/Place";
import {PlaceService} from "../../../service/place.service";
import {Table} from "primeng/table";
import {ScannerComponent} from "../../../scanner/scanner.component";
import {SubjectService} from "../../../service/subject.service";
import {Subject} from "../../../model/Subject";

@Component({
  selector: 'app-places',
  templateUrl: './place.component.html',
  styleUrls: ['./place.component.scss']
})
export class PlaceComponent implements OnInit {
  loading: boolean = false;
  subjects: Subject[] = [];

  constructor(private placeService: PlaceService, private subjectService:SubjectService) {
  }

  places: Place[] = []
  private clonedPlaces: { [id: number]: Place; } = {};

  @ViewChild('scanner') scanner: ScannerComponent | undefined;
  private scanningFor: Place | undefined;
  shownQr: string | null = null;
  showQrDialog = false;

  ngOnInit(): void {
    this.loading = true
    this.placeService.loadAll().subscribe(
      result => this.places = result,
      error => console.error(error),
      () => this.loading = false)
    this.subjectService.loadAll().subscribe(
      result=>this.subjects = result
    )
  }

  onRowEditSave(place: Place, ri: number) {
    this.placeService.save(place).subscribe(success => {
      this.places[ri] = success
      delete this.clonedPlaces[place.id]
    }, (error) => {
      console.error(error)
      delete this.clonedPlaces[place.id]
      if (place.id < 0) this.removePlace(place)
      else this.places[ri] = place
    })
  }

  onRowEditInit(place: Place) {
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
    this.onRowEditInit(place)
  }

  onDelete(place: Place) {
    this.placeService.delete(place.id).subscribe(
      () => this.removePlace(place)
    )
  }

  private removePlace(place: Place) {
    this.places = this.places.filter(p => p !== place)
  }



  scanQr(place: Place) {
    this.scanningFor = place
    this.scanner!.start()
  }

  scanSuccess(qr: string) {
    if (this.scanningFor != null) {
      this.scanningFor.qr = qr
    }
  }
}
