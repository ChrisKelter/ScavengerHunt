import {Component, OnInit} from '@angular/core';
import {UserService} from "../../service/user.service";
import {User} from "../../model/user";
import {MenuItem} from 'primeng/api';
import {AuthenticationService} from "../../authentication/authentication.service";

@Component({
  selector: 'app-secured',
  templateUrl: './secured.component.html',
  styleUrls: ['./secured.component.css']
})
export class SecuredComponent implements OnInit {
  user?: User;
  userItems: MenuItem[] = [];
  userDisplayName?: string
  isAdmin = false


  constructor(private userService: UserService, private authService: AuthenticationService) {
    this.authService.isAdmin().subscribe(a => this.isAdmin = a);
    this.userItems = [
      {
        label: 'Verwaltung',
        icon: 'pi pi-cog',
        routerLink: '/admin',
        visible: this.isAdmin
      },
      {
        label: 'Feedback',
        icon: 'pi pi-fw pi-comment',
        routerLink: '/secured/feedback',
      },
      {
        label: 'Abmelden',
        icon: 'pi pi-fw pi-sign-out',
        command: () => {
          this.authService.logout();
        }
      }
    ];
  }

  ngOnInit(): void {
    this.loadCurrentUser()
  }

  loadCurrentUser(): void {
    this.userService.current().subscribe(u => {
      this.user = u
      this.userDisplayName = this.user.firstName + ' ' + this.user.lastName
    });
  }

}
