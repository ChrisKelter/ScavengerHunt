import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.scss']
})
export class WelcomeComponent implements OnInit {
  joinAction: boolean = false;
  createAction: boolean = false;

  constructor() { }

  ngOnInit(): void {
  }

  doJoin(): void {
    this.joinAction = true;
  }

  doCreate(): void {
    this.createAction = true;
  }

}
