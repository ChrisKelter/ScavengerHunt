import {Component, Input, OnInit} from '@angular/core';
import {MenuItem} from "primeng/api";

@Component({
  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.css']
})
export class MenuComponent implements OnInit {
  @Input() userDisplayName?: string
  @Input() menuItems: MenuItem[] = []
  @Input() userMenuItems: MenuItem[] = []

  constructor() { }

  ngOnInit(): void {
  }

}
