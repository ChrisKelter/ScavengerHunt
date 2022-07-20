import {Component, OnInit, ViewChild} from '@angular/core';
import {Table} from "primeng/table";
import {User} from "../../../model/user";
import {
  AbstractControl,
  AbstractControlOptions,
  AsyncValidatorFn,
  FormBuilder,
  FormGroup,
  Validators
} from "@angular/forms";
import {UserRole} from "../../../model/userRole";
import {UserService} from "../../../service/user.service";
import {ConfirmationService, MessageService} from "primeng/api";
import {CustomValidators} from "../../../util/CustomValidators";
import {GenderType} from "../../../model/generType";

@Component({
  selector: 'app-user-management',
  templateUrl: './user-management.component.html',
  styleUrls: ['./user-management.component.css'],
  providers: [ConfirmationService, MessageService]
})
export class UserManagementComponent implements OnInit {
  @ViewChild('user_table') userTable?: Table;
  users: User[] = [];
  loading = true;
  user: User | undefined;
  loadingRows = Array(5).fill(0);
  userDialog = false;
  userRoleDialog = false;
  userInfoDialog = false
  userForm: FormGroup;
  editUser: User | undefined;
  selectedRoles: UserRole[] = [];


  constructor(private userService: UserService,
              private confirmationService: ConfirmationService,
              private messageService: MessageService,
              formBuilder: FormBuilder) {
    const controlOptions: AbstractControlOptions = {
      validators: CustomValidators.passwordConfirming()
    }

    // Strong password strength regarding primeng doc
    const passwordStrength = new RegExp("^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.{8,})");

    this.userForm = formBuilder.group({
      userName: [undefined],
      firstName: [undefined, Validators.required],
      lastName: [undefined, Validators.required],
      password: [undefined, [Validators.pattern(passwordStrength)]],
      passwordConfirm: [undefined],
      email: [undefined, [Validators.required, Validators.email]],
      gender: [undefined, Validators.required]
    }, controlOptions)
  }

  ngOnInit(): void {
    this.loadUsers();
    this.loadCurrentUser();
  }

  loadUsers(): void {
    this.loading = true;
    this.userService.all().subscribe(
      u => {
        this.users = u;
        this.loading = false;
      },
      () => {
        this.loading = false;
      }
    );
  }

  loadCurrentUser(): void {
    this.userService.current().subscribe(u =>  this.user = u);
  }

  filterUsers(event: Event): void {
    const target = (event.target as HTMLInputElement)
    this.userTable?.filterGlobal(target.value, 'contains')
  }

  onOpenInfo(user: User): void {
    this.editUser = user
    this.userInfoDialog = true
  }

  onOpenNew(): void {
    this.editUser = undefined;
    this.UserNameControl?.enable();
    this.UserNameControl?.setAsyncValidators(this.UserNameValidators);
    this.UserNameControl?.setValidators(Validators.required)
    this.userForm.reset();
    this.userDialog = true; // display dialog
  }

  onOpenEdit(user: User): void {
    this.editUser = user;
    this.UserNameControl?.disable();
    this.UserNameControl?.clearAsyncValidators()
    this.UserNameControl?.clearValidators()
    this.userForm.reset();
    this.userForm.patchValue(this.editUser);
    this.userDialog = true; // display dialog
  }

  onOpenChangeRole(user: User): void {
    this.editUser = user;
    this.selectedRoles = user.roles;
    this.userRoleDialog = true;
  }

  doSave(): void {
    if (this.editUser) {
      this.doUpdateUser();
    } else {
      this.doCreateNewUser();
    }
  }

  doCreateNewUser(): void {
    const user: User = this.userForm.getRawValue()
    this.userService.create(user).subscribe(
      () => {
        this.messageService.add({severity: 'success', summary: 'Benutzer erfolgreich hinzugefügt'})
        this.userService.load(user.userName).subscribe(u => this.addOrUpdateUser(u));
        this.userDialog = false;
      },
      () => {
        this.messageService.add({severity: 'error', summary: 'Benutzer konnte nicht erstellt werden'})
      }
    );
  }

  doUpdateUser(): void {
    if (!this.editUser) return;
    const user: User = this.userForm.getRawValue()
    user.id = this.editUser.id;
    this.userService.update(user).subscribe(
      () => {
        this.messageService.add({severity: 'success', summary: 'Benutzer erfolgreich geändert'})
        this.userService.load(user.userName).subscribe(u => this.addOrUpdateUser(u));
        this.userDialog = false;
      },
      () => {
        this.messageService.add({severity: 'error', summary: 'Benutzer konnte nicht geändert werden'})
      }
    )
  }

  onOpenRemove(user: User, event: Event): void {
    this.confirmationService.confirm({
      target: event.target as HTMLInputElement,
      message: 'Are you sure that you want to proceed?',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        this.userService.remove(user).subscribe(
          () => {
            // success
            this.messageService.add({severity: 'success', summary: 'User successfully removed'});
            this.users = this.users.filter(u => u.userName !== user.userName);
          },
          () => {
            // fail
            this.messageService.add({severity: 'error', summary: 'Failed to remove user'});
          }
        )
      }
    });
  }

  public addOrUpdateUser(user: User): void {
    const idx = this.users.findIndex(u => u.userName === user.userName);
    if (idx < 0) {
      this.users.push(user);
    } else {
      this.users[idx] = user;
    }
  }

  public doResendConfirmationMail(): void {
    if (!this.editUser) return;

    this.userService.resendConfirmationMail(this.editUser).subscribe(
      () => {
        this.messageService.add({severity: 'success', summary: 'Email erneut gesendet.'});
      },
      () => {
        this.messageService.add({severity: 'error', summary: 'Email konnte nicht gesendet werden.'});
      }
    )
  }

  public doUpdateRoles(): void {
    if (!this.editUser) return;
    this.userService.updateRoles(this.editUser, this.selectedRoles).subscribe(
      () => {
        this.messageService.add({severity: 'success', summary: 'Rollen wurden erfolgreich geändert.'});
        this.userService.load(this.editUser!.userName).subscribe(u => this.addOrUpdateUser(u));
        this.userRoleDialog = false;
      },
      () => {
        this.messageService.add({severity: 'error', summary: 'Rollen ändern fehlgeschlagen'});
      }
    )
  }

  public getGenderByNumber(gender: GenderType): string {
    return GenderType[gender]
  }

  get currentUsername(): string | undefined {
    return this.user?.userName;
  }

  get GenderTypes() {
    return Object.entries(GenderType)
      .filter(value => isNaN(Number(value[0])))
      .map(value => {
        return {
          content: value[1],
          name: value[0]
        }
      });
  }

  get UserNameValidators(): AsyncValidatorFn {
    return CustomValidators.usernameNotTaken(this.userService)
  }

  get UserNameControl():  AbstractControl | null {
    return this.userForm.get('userName');
  }

  get UserRolesArray(): string[] {
    return Object.values(UserRole);
  }
}
