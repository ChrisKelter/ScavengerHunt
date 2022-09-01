import {Component, OnInit, ViewChild} from '@angular/core';
import {Table} from "primeng/table";
import {Subject} from "../../../model/subject";
import {ConfirmationService, MessageService} from "primeng/api";
import {Place} from "../../../model/place";
import {PlaceService} from "../../../service/place.service";
import {SubjectService} from "../../../service/subject.service";
import {createHeader} from 'src/app/util/pdfUtil';
import {jsPDF} from "jspdf";
import {Coordinate} from "../../../model/coordinate";
import {FormBuilder, FormGroup, Validators} from "@angular/forms";

@Component({
  selector: 'app-place-management',
  templateUrl: './place-management.component.html',
  styleUrls: ['./place-management.component.css'],
  providers: [MessageService, ConfirmationService]
})
export class PlaceManagementComponent implements OnInit {
  @ViewChild(Table) placeTable?: Table;
  loading: boolean = true;
  subjects: Subject[] = [];
  placeDialogForm: FormGroup;
  displayPlaceDialog: boolean = false
  places: Place[] = []
  dialogPlace: Place = new Place();
  shownQr: string | null = null;
  showQrDialog = false;
  isUniquePoints = false

  constructor(private placeService: PlaceService,
              private subjectService: SubjectService,
              private confirmationService: ConfirmationService,
              private messageService: MessageService,
              formBuilder: FormBuilder) {
    this.placeDialogForm = formBuilder.group({
      name: [undefined, Validators.required],
      description: [undefined, Validators.required],
      subject: [undefined],
      lo: [undefined],
      la: [undefined],
      uniquePoints: [null],
      isUniquePoints: [this.isUniquePoints]
    })
  }

  ngOnInit(): void {
    this.loadPlaces()
    this.loadSubjects()
  }

  loadSubjects(): void {
    this.subjectService.loadAll().subscribe(
      result => {
        this.subjects = result
      },
      _ => {
        this.messageService.add({severity: 'error', summary: 'Studienrichtungen konnten nicht geladen werden'})
      }
    )
  }

  loadPlaces(): void {
    this.placeService.loadAll().subscribe(
      result => {
        this.places = result;
        this.loading = false
      },
      _ => {
        this.messageService.add({severity: 'error', summary: 'Orte konnten nicht geladenw erden'})
      }
    )
  }


  onFilter(event: Event): void {
    this.placeTable?.filterGlobal((event.target as HTMLInputElement).value, 'contains')
  }


  onOpenDialog(place?: Place) {
    this.placeDialogForm.reset();
    if (place) {
      this.dialogPlace = place;
      this.placeDialogForm.patchValue(this.dialogPlace)
      this.placeDialogForm.get('subject')?.setValue(this.dialogPlace.subject?.id)
      this.placeDialogForm.get('la')?.setValue(this.dialogPlace.coordinates?.latitude)
      this.placeDialogForm.get('lo')?.setValue(this.dialogPlace.coordinates?.longitude)
      this.setUniquePoints(this.dialogPlace.uniquePoints != null);  // enable if unique points are set
    } else {
      this.dialogPlace = new Place()
      this.placeDialogForm.patchValue(this.dialogPlace)
      this.setUniquePoints(false);  // disable defalt for new place
    }

    this.displayPlaceDialog = true
  }

  private setUniquePoints(value: boolean) {
    this.isUniquePoints = value;
    this.placeDialogForm.get('isUniquePoints')?.setValue(this.isUniquePoints);
  }

  doSave(): void {
    const place = this.getPlaceFromForm();
    if (!this.isUniquePoints) {
      place.uniquePoints = null;
    }
    if (this.dialogPlace.id.startsWith('_')) {
      this.placeService.create(place).subscribe(
        newPlace => {
          this.places.push(newPlace)
          this.messageService.add({severity: 'success', summary: 'Ort wurde erfolgreich erstellt'})
          this.displayPlaceDialog = false
        },
        _ => {
          this.messageService.add({severity: 'error', summary: 'Ort konnte nicht gespeichert werden'})
        }
      )
    } else {
      this.placeService.update(place).subscribe(
        p => {
          this.updatePlaceInList(p)
          this.messageService.add({severity: 'success', summary: 'Ort wurde erfolgreich gepseichert'})
          this.displayPlaceDialog = false
        },
        _ => {
          this.messageService.add({severity: 'error', summary: 'Änderungen konnten nicht gespeichert werden'})
        }
      )
    }
  }

  private getPlaceFromForm(): Place {
    const name = this.placeDialogForm.get('name')?.value
    const description = this.placeDialogForm.get('description')?.value
    const subjectId = this.placeDialogForm.get('subject')?.value
    const subject = this.subjects.find(s => s.id = subjectId)
    const la = this.placeDialogForm.get('la')?.value
    const lo = this.placeDialogForm.get('lo')?.value
    const uniquePoints = this.isUniquePoints ? this.placeDialogForm.get('uniquePoints')?.value : 0;
    let coordinates = undefined
    if (la && lo) {
      coordinates = new Coordinate(
        la,
        lo
      )
    }

    return new Place(
      this.dialogPlace.id,
      name,
      description,
      uniquePoints,
      new Date(),
      new Date(),
      subject,
      coordinates
    )
  }

  private updatePlaceInList(place: Place): void {
    const idx = this.places.findIndex(p => p.id === place.id);
    if (idx >= 0) {
      this.places[idx] = place;
    }
  }

  handleUniquePointsChange(e: any) {
    this.isUniquePoints = e.checked
    let uniquePointsControl = this.placeDialogForm.controls.uniquePoints;
    uniquePointsControl.setValidators(this.isUniquePoints ? Validators.required : null);
    uniquePointsControl.updateValueAndValidity();
  }


  confirmRemove(event: Event, place: Place) {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'Wollen Sie den Ort wirklich löschen?',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Ja',
      rejectLabel: 'Nein',
      accept: () => {
        //confirm action
        this.doRemove(place)
      },
      reject: () => {
        //reject action
      }
    });
  }

  doRemove(place: Place) {
    this.placeService.delete(place.id).subscribe(
      () => {
        this.messageService.add({severity: 'success', summary: 'Ort gelöscht'})
        this.removePlaceFromList(place)
      }, () => {
        this.messageService.add({severity: 'error', summary: 'Löschen fehlgeschlagen'})
      }
    )
  }

  private removePlaceFromList(place: Place) {
    this.places = this.places.filter(p => p !== place)
  }

  async exportPdf() {
    const doc = new jsPDF('p', 'pt', 'a4');
    const pageWidth = doc.internal.pageSize.width;

    for (const place of this.places) {
      createHeader(doc)

      // Title - name of place
      doc.setFontSize(70);
      const title = doc.splitTextToSize(place.name, pageWidth)
      doc.text(title, pageWidth / 2, 150, {align: "center"})

      // QR Code image
      const imageSize = 570
      const leftSpace = (pageWidth - imageSize) / 2
      const qrSelector = `#qr-${place.id} canvas`;
      const qrCanvas = document.querySelector(qrSelector) as HTMLCanvasElement
      doc.addImage(qrCanvas, "png", leftSpace, 250, imageSize, imageSize)

      doc.addPage()
    }
    // delete last empty page
    doc.deletePage(doc.getNumberOfPages())
    doc.save('places.pdf')
  }
}
