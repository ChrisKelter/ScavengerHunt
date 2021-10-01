import {AfterViewChecked, AfterViewInit, Component, OnInit, ViewChild} from '@angular/core';
import {User} from "../../../model/User";
import {ConfirmationService, MessageService} from "primeng/api";
import {UserService} from "../../../service/user.service";
import {Table} from "primeng/table";
import {jsPDF} from 'jspdf';
import 'jspdf-autotable';
import autoTable from "jspdf-autotable";
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {Subject} from "../../../model/Subject";
import {SubjectService} from "../../../service/subject.service";
import {createHeader} from "../../../util/pdfUtil";
import {UserRole} from "../../../model/UserRole";

@Component({
  selector: 'app-user',
  providers: [MessageService,ConfirmationService],
  templateUrl: './user.component.html',
  styleUrls: ['./user.component.scss']
})
export class UserComponent implements OnInit, AfterViewChecked {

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
      roles: [undefined, Validators.required],
      password: [undefined, Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadUsers()
    this.subjectService.loadAll().subscribe(value => this.subjects = value);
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

  get userRoles(): string[] {
    return Object.keys(UserRole);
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
    this.userForm.get('username')?.enable()
    this.setUsernameAndPasswordValidators()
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
        this.userDialog = false;
      },
      error => this.messageService.add({severity: 'error', summary: 'Benutzer konnte nicht hinzugefügt werden'})
    );
  }

  doUpdate(): void {
    this.userService.update(this.userForm.getRawValue()).subscribe(
      success => {
        this.user = success;
        this.doUpdateUserInTable(success);
        this.messageService.add({severity: 'success', summary: 'Benutzer bearbeitet'})
        this.userDialog = false;
      },
      error => this.messageService.add({severity: 'error', summary: 'Speichern fehlgeschlagen'})
    )
  }

  doUpdateUserInTable(user: User) {
    this.users = this.users.filter(u => u.username !== user.username)
    this.users = [ ...this.users, user ];
  }

  onOpenEdit(user: User): void {
    this.user = {...user};
    this.userDialog = true;
    this.clearUsernameAndPasswordValidators()
    this.userForm.get('username')?.disable()
    this.userForm.patchValue(this.user);
  }

  clearUsernameAndPasswordValidators(): void {
    this.userForm.get('password')?.clearValidators()
    this.userForm.get('password')?.updateValueAndValidity()
    this.userForm.get('username')?.clearValidators()
    this.userForm.get('username')?.updateValueAndValidity()
  }

  setUsernameAndPasswordValidators(): void {
    this.userForm.get('password')?.setValidators(Validators.required)
    this.userForm.get('password')?.updateValueAndValidity()
    this.userForm.get('username')?.setValidators(Validators.required)
    this.userForm.get('username')?.updateValueAndValidity()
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
    this.userService.removeList(users).subscribe(
      success => {
        users.forEach(u => this.users = this.users.filter(fu => fu.username !== u.username))
        this.messageService.add({severity: 'success', summary: users.length + ' Benutzer wurden gelöscht'})
      },
      error => this.messageService.add({severity: 'error', summary: 'Benutzer konnten nicht gelöscht werden'})
    )
  }

  exportPdf() {
    const exp = "{total_pages_count_string}"

    const doc = new jsPDF('p', 'pt', 'a4');
    autoTable(doc, {
      head: [['Name', 'Email', 'Telefon-Nr.', 'Studienrichtung']],
      body: this.userService.convertUsers(this.users),
      showHead: "everyPage",
      didDrawPage: (data) => {
        // ++ Header
        createHeader(doc)

        // ++ Footer
        doc.setFontSize(10);

        const pageHeight = doc.internal.pageSize.height
        doc.text(data.pageNumber + ' von ' + exp, data.settings.margin.left, pageHeight - 15);
      },
      margin: {top: 60, bottom: 10}
    });
    doc.putTotalPages(exp)
    doc.save('participants.pdf')
  }

  toggleSave(user: User) {
    this.userService.update(user).subscribe(
      u => {
        this.doUpdateUserInTable(u);
        this.messageService.add({severity: 'success', summary: u.firstName+( u.checked ? " ein" : " aus") +'gecheckt'})
      },
      error => {
        this.messageService.add({severity: 'error', summary: ( user.checked ? "Ein" : "Aus") +'checken von '+user.username+' fehlgeschlagen'})
        console.error(error)
        // revert checked state
        user.checked = !user.checked
        this.doUpdateUserInTable(user)
      }
    )
  }
}
