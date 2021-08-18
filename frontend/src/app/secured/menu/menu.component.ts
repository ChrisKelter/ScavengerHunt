import {Component, OnInit} from '@angular/core';
import {AuthenticationService} from "../../service/authentication.service";

@Component({
  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.scss']
})
export class MenuComponent implements OnInit {

  name: string = ""
  isAdmin=false;

  constructor(private authService: AuthenticationService) {
  }

  ngOnInit(): void {
    this.authService.getName().subscribe(name => this.name = name)
    this.authService.isAdmin().subscribe(isAdmin=>this.isAdmin=isAdmin)
  }

  doLogout() {
    this.authService.logout()
  }
}
