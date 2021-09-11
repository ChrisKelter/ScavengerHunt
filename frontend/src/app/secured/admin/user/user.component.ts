import {Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {User} from "../../../model/User";
import {ConfirmationService, MessageService} from "primeng/api";
import {UserService} from "../../../service/user.service";
import {Table} from "primeng/table";
import { jsPDF } from 'jspdf';
import 'jspdf-autotable';
import autoTable from "jspdf-autotable";
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Subject} from "../../../model/Subject";
import {SubjectService} from "../../../service/subject.service";
import {Place} from "../../../model/Place";

@Component({
  selector: 'app-user',
  providers: [MessageService,ConfirmationService],
  templateUrl: './user.component.html',
  styleUrls: ['./user.component.scss']
})
export class UserComponent implements OnInit {

  @ViewChild(Table) userTable?: Table;
  userDialog: boolean = false;
  userInfoDialog: boolean = false;
  loadingUsers: boolean = true;
  users: User[] = [];
  user: User | null = null;
  selectedUsers: User[] = [];
  exportColumns: any[] = [];
  userForm: FormGroup;
  subjects: Subject[] = [];

  constructor(private messageService: MessageService,
              private confirmationService: ConfirmationService,
              private userService: UserService,
              private formBuilder: FormBuilder,
              private subjectService: SubjectService) {
    this.userForm = this.formBuilder.group({
      username: [undefined, Validators.required],
      firstName: [undefined, Validators.required],
      lastName: [undefined, Validators.required],
      email: [undefined, Validators.email],
      mobile: [undefined, Validators.required],
      subject: [undefined, Validators.required],
      password: [undefined, Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadUsers()
    this.subjectService.loadAll().subscribe(value => this.subjects = value);
  }

  loadUsers(): void {
    this.userService.all().subscribe(
      success => {
        this.users = success
        this.loadingUsers = false
      },
      () => this.messageService.add({severity: 'error', summary: 'Benutzer konnten nicht geladen werden'}),
    );
  }

  onFilter(event: Event): void {
    this.userTable?.filterGlobal((event.target as HTMLInputElement).value, 'contains')
  }

  onOpenNew(): void {
    this.userForm.reset()
    this.user = null;
    this.userDialog = true;
    this.userForm.get('password')?.setValidators(Validators.required)
    this.userForm.get('username')?.setValidators(Validators.required)
  }

  onSave(): void {
    if (this.user) {
      this.doUpdate()
    } else {
      this.doCreate();
    }
  }

  doCreate(): void {
    this.userService.create(this.userForm.getRawValue()).subscribe(
      success => {
        this.users.push(success);
        this.messageService.add({severity: 'success', summary: 'Neuen Benutzer hinzugefügt'})
      },
      error => this.messageService.add({severity: 'error', summary: 'Benutzer konnte nicht hinzugefügt werden'})
    );
  }

  doUpdate(): void {
    this.userService.update(this.userForm.getRawValue()).subscribe(
      success => {
        this.user = success;
        this.messageService.add({severity: 'success', summary: 'Benutzer bearbeitet'})
      },
      error => this.messageService.add({severity: 'error', summary: 'Speichern fehlgeschlagen'})
    )
  }

  onOpenEdit(user: User): void {
    this.user = {...user};
    this.userDialog = true;
    this.userForm.get('password')?.clearValidators()
    this.userForm.get('username')?.clearValidators()
    this.userForm.patchValue(this.user);
  }

  onOpenInfo(user: User): void {
    this.user = user;
    this.userInfoDialog = true;
  }

  onRemoveUser(event: Event, user: User): void {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'Wollen Sie den Benutzer wirklich löschen?',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Ja',
      rejectLabel: 'Nein',
      accept: () => {
        //confirm action
        this.doDelete([user])
      },
      reject: () => {
        //reject action
      }
    });
  }

  onRemoveSelectedUsers(event: Event): void {
    this.confirmationService.confirm({
      target: event.target as EventTarget,
      message: 'Wollen Sie ' + this.selectedUsers.length +' Benutzer wirklich löschen?',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Ja',
      rejectLabel: 'Nein',
      accept: () => {
        //confirm action
        this.doDelete(this.selectedUsers)
      },
      reject: () => {
        //reject action
      }
    });
  }

  doDelete(users:User[]): void {

  }

  exportPdf() {
    var logo = new Image()
    logo.src = 'assets/natwi-technik-logo.png'
    const exp = "{total_pages_count_string}"

    const doc = new jsPDF('p', 'pt', 'a4');
    autoTable(doc, {
      head: [['Name', 'Email', 'Telefon-Nr.', 'Studienrichtung']],
      body: this.userService.convertUsers(this.users),
      showHead: "everyPage",
      didDrawPage: (data) => {
        // ++ Header
        doc.setFontSize(15);
        doc.setTextColor(40);
        doc.addImage(logo, 'png', data.settings.margin.left, 15, 72,32)
        doc.text("Erstsemestrigentutorium WS2021/22", data.settings.margin.left + 90, 40)


        // ++ Footer
        doc.setFontSize(10);

        // jsPDF 1.4+ uses getWidth, <1.4 uses .width
        var pageSize = doc.internal.pageSize;
        var pageHeight = pageSize.height ? pageSize.height : pageSize.getHeight();
        doc.text(data.pageNumber + ' von ' + exp, data.settings.margin.left, pageHeight - 15);
      },
      margin: {top: 60, bottom: 10}
    });
    doc.putTotalPages(exp)
    doc.save('participants.pdf')
  }

}
