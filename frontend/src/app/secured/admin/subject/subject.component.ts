import {AfterViewInit, Component, OnInit, ViewChild} from '@angular/core';
import {Table} from "primeng/table";
import {User} from "../../../model/User";
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Subject} from "../../../model/Subject";
import {ConfirmationService, MessageService} from "primeng/api";
import {SubjectService} from "../../../service/subject.service";

@Component({
  selector: 'app-subject',
  providers: [MessageService, ConfirmationService],
  templateUrl: './subject.component.html',
  styleUrls: ['./subject.component.scss']
})
export class SubjectComponent implements OnInit, AfterViewInit {
  @ViewChild(Table) subjectTable?: Table;
  subjectDialog: boolean = false;
  loadingSubjects: boolean = true;
  subjects: Subject[] = [];
  subject: Subject | null = null;
  exportColumns: any[] = [];
  subjectForm: FormGroup;
  clonedSubjects: {[s: string]: Subject} = {}

  constructor(private messageService: MessageService,
              private confirmationService: ConfirmationService,
              private formBuilder: FormBuilder,
              private subjectService: SubjectService) {
    this.subjectForm = this.formBuilder.group({
      name: [undefined, Validators.required]
    })
  }

  ngOnInit(): void {
    this.loadSubjects()
  }

  ngAfterViewInit() {
    this.setTableContainerHeight()
  }

  onResize(event: Event) {
    this.setTableContainerHeight()
  }

  setTableContainerHeight() {
    const tableContainer = document.getElementById('table-container');
    console.log(tableContainer?.parentElement)
    if (tableContainer && tableContainer.parentElement) {
      tableContainer.style.height = tableContainer.parentElement.offsetHeight - 300 + 'px'
    }
  }

  loadSubjects(): void {
    this.subjectService.loadAll().subscribe(
      success => {
        this.subjects = success
        this.loadingSubjects = false
      },
      () => this.messageService.add({severity: 'error', summary: 'Studienrichtungen konnten nicht geladen werden'}),
    );
  }

  onFilter(event: Event): void {
    this.subjectTable?.filterGlobal((event.target as HTMLInputElement).value, 'contains')
  }

  onCreateNew(): void {
    const subject = new Subject('')
    this.subjects.unshift(subject)
    this.subjectTable?.initRowEdit(subject)
    this.onRowEditInit(subject)
  }

  onRowEditInit(subject: Subject) {
    this.clonedSubjects[subject.id] = {...subject};
  }

  onRowEditSave(subject: Subject, index: number) {
    if (subject.name.length > 0) {
      if (subject.id <= 0) {
        this.doCreate(subject)
      } else {
        delete this.clonedSubjects[subject.id];
        this.doUpdate(subject, index)
      }
    }
  }

  onRowEditCancel(subject: Subject, index: number) {
    if (subject.id <= 0) {
      // cancel create new subject
      this.subjects.splice(0,1)
      delete this.clonedSubjects[subject.id];
    } else {
      // cancel edit existing subject
      this.subjects[index] = this.clonedSubjects[subject.id];
      delete this.clonedSubjects[subject.id];
    }
  }


  doCreate(subject: Subject): void {
    this.subjectService.create(subject).subscribe(
      success => {
        this.messageService.add({severity: 'success', summary: 'Neue Studienrichtung hinzugefügt'})
        this.subjectDialog = false;
      },
      error => this.messageService.add({severity: 'error', summary: 'Studienrichtung konnte nicht hinzugefügt werden'})
    );
  }

  doUpdate(subject: Subject, index: number): void {
    this.subjectService.update(subject).subscribe(
      success => {
        this.subject = success;
        this.messageService.add({severity: 'success', summary: 'Studienrichtung bearbeitet'})
        this.subjectDialog = false;
      },
      error => {
        this.onRowEditCancel(subject, index)
        this.messageService.add({severity: 'error', summary: 'Speichern fehlgeschlagen'})
      }
    )
  }

  onRemoveSubject(event: Event, subject: Subject): void {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'Soll die Studienrichtung wirklich entfernt werden?',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Ja',
      rejectLabel: 'Nein',
      accept: () => {
        //confirm action
        this.doDelete(subject)
      },
      reject: () => {
        //reject action
      }
    });
  }

  doDelete(subject: Subject): void {
    this.subjectService.remove(subject).subscribe(
      success => {
        this.subjects = this.subjects.filter(s => s.id !== subject.id)
        this.messageService.add({severity: 'success', summary: 'Studienrichtung wurde gelöscht'})
      },
      error => this.messageService.add({severity: 'error', summary: 'Studienrichtung konnten nicht gelöscht werden'})
    )
  }

}
