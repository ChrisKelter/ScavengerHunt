import {AfterViewChecked, Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {Place} from "../../../model/Place";
import {PlaceService} from "../../../service/place.service";
import {Table} from "primeng/table";
import {ScannerComponent} from "../../../scanner/scanner.component";
import {SubjectService} from "../../../service/subject.service";
import {AllSubject, Subject} from "../../../model/Subject";
import {ConfirmationService, MessageService} from "primeng/api";
import {jsPDF} from "jspdf";
import {createHeader} from "../../../util/pdfUtil";

@Component({
  selector: 'app-places',
  providers: [MessageService, ConfirmationService],
  templateUrl: './place.component.html',
  styleUrls: ['./place.component.scss']
})
export class PlaceComponent implements OnInit, AfterViewChecked {
  @ViewChild(Table) placeTable?: Table;
  loading: boolean = false;
  subjects: Subject[] = [];

  constructor(private placeService: PlaceService,
              private subjectService: SubjectService,
              private confirmationService: ConfirmationService,
              private messageService: MessageService) {
  }

  places: Place[] = []
  private clonedPlaces: { [id: string]: Place; } = {};

  @ViewChild('scanner') scanner: ScannerComponent | undefined;
  @ViewChild('container') container: ElementRef | undefined;
  shownQr: string | null = null;
  showQrDialog = false;

  ngOnInit(): void {
    this.loading = true
    this.placeService.loadAll().subscribe(
      result => {
        this.places = result;
        this.loading = false
      },
      error => console.error(error)
    )
    this.subjectService.loadAll().subscribe(
      result => {
        this.subjects = result
        this.subjects.push(AllSubject)
      }
    )
  }

  ngAfterViewChecked() {
    this.setTableContainerHeight()
  }

  onResize(event: Event) {
    this.setTableContainerHeight()
  }

  setTableContainerHeight() {
    const tableContainer = document.getElementById('table-container');
    if (tableContainer && tableContainer.parentElement) {
      tableContainer.style.height = tableContainer.parentElement.offsetHeight - 300 + 'px'
    }
  }


  onFilter(event: Event): void {
    console.log(this.placeTable)
    this.placeTable?.filterGlobal((event.target as HTMLInputElement).value, 'contains')
  }

  onRowEditSave(place: Place, ri: number) {
    this.placeService.save(place).subscribe(success => {
      if (place.id.startsWith('_')) {
        this.removePlace(place)
        delete this.clonedPlaces[place.id]
        this.places.push(success)
      } else {
        this.places[ri] = success;
      }

      this.messageService.add({severity: 'success', summary: 'Erfolgreich gespeichert.'})
    }, () => {
      delete this.clonedPlaces[place.id]
      if (place.id.startsWith('_')) this.removePlace(place)
      else this.places[ri] = place

      this.messageService.add({severity: 'error', summary: 'Speichern fehlgeschlagen.'})
    })
  }

  onRowEditInit(place: Place) {
    this.clonedPlaces[place.id] = place
  }

  onRowEditCancel(place: Place, ri: number) {
    if (place.id.startsWith('_')) this.removePlace(place)
    else this.places[ri] = this.clonedPlaces[place.id]
  }

  addRow() {
    let place = new Place();
    this.placeTable?.value.unshift(place)
    this.placeTable?.initRowEdit(place)
    this.onRowEditInit(place)
  }

  onDelete(place: Place) {
    this.placeService.delete(place.id).subscribe(
      () => {
        this.messageService.add({severity: 'success', summary: 'Ort gelöscht'})
        this.removePlace(place)
      }, () => {
        this.messageService.add({severity: 'error', summary: 'Löschen fehlgeschlagen'})
      }
    )
  }

  private removePlace(place: Place) {
    this.places = this.places.filter(p => p !== place)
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
        this.onDelete(place)
      },
      reject: () => {
        //reject action
      }
    });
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
