import {Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {User} from "../../../model/User";
import {ConfirmationService, MessageService} from "primeng/api";
import {UserService} from "../../../service/user.service";
import {Table} from "primeng/table";
import { jsPDF } from 'jspdf';
import 'jspdf-autotable';
import autoTable from "jspdf-autotable";

@Component({
  selector: 'app-user',
  providers: [MessageService,ConfirmationService],
  templateUrl: './user.component.html',
  styleUrls: ['./user.component.scss']
})
export class UserComponent implements OnInit {

  @ViewChild(Table) userTable?: Table;
  userDialog: boolean = false;
  loadingUsers: boolean = true;
  users: User[] = [];
  user: User | null = null;
  selectedUsers: User[] = [];
  exportColumns: any[] = [];

  constructor(private messageService: MessageService,
              private confirmationService: ConfirmationService,
              private userService: UserService) { }

  ngOnInit(): void {
    this.loadUsers()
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
    this.user = null;
    this.userDialog = true;
  }

  onOpenEdit(user: User): void {
    this.user = {...user};
    this.userDialog = true;
  }

  onOpenInfo(user: User): void {

  }

  onRemoveUser(user: User): void {

  }

  onRemoveSelectedUsers(): void {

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
