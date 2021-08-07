import {Component, OnInit} from '@angular/core';
import {AuthenticationService} from "../../service/authentication.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.scss']
})
export class MenuComponent implements OnInit {

  name: string = ""
  isAdmin=false;

  constructor(private authService: AuthenticationService, private router: Router) {
  }

  ngOnInit(): void {
    this.authService.getName().subscribe(name => this.name = name)
    this.authService.isAdmin().subscribe(isAdmin=>this.isAdmin=isAdmin)
  }

  doLogout() {
    this.authService.logout()
    this.router.navigate(['/login']);
  }
}
