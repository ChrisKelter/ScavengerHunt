import {Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {User} from "../../../model/User";
import {ConfirmationService, MessageService} from "primeng/api";
import {UserService} from "../../../service/user.service";
import {Table} from "primeng/table";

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

  onRemoveUser(user: User): void {

  }

  onRemoveSelectedUsers(): void {

  }

}
