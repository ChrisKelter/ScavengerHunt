import {Component, OnInit} from '@angular/core';
import {HttpClient} from "@angular/common/http";

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit{
  title = 'frontend';
  greet: string = "loaing...";
  constructor(private http:HttpClient) {
  }
  ngOnInit(){
    this.http.get("/api/hello", {responseType: "text"})
      .subscribe(
      value => {
        console.info("hello success: ", value)
        this.greet = value
      },
      error => {
        console.info("hello failed: ", JSON.stringify(error))
        this.greet = error?.error ?? JSON.stringify(error)
      }
    )
  }
}
