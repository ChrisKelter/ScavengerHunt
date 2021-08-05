import {Component, OnInit} from '@angular/core';
import {HelloService} from "../../service/hello.service";

@Component({
  selector: 'app-hello',
  templateUrl: './hello.component.html',
  styleUrls: ['./hello.component.scss']
})
export class HelloComponent implements OnInit {

  constructor(private helloService: HelloService) {
  }

  greeting: string = "Loading..."

  ngOnInit(): void {
    this.helloService.hello().subscribe(
      value => {
        console.info("hello success: ", value)
        this.greeting = value
      },
      error => {
        console.info("hello failed: ", error)
        this.greeting = error?.error?.message ?? error
      }
    )
  }
}
