import { Injectable } from '@angular/core';
import {HttpClient} from "@angular/common/http";
import {Observable} from "rxjs";

@Injectable({
  providedIn: 'root'
})
export class HelloService {

  constructor(private http:HttpClient) { }

  hello(): Observable<string> {
    return this.http.get("/api/hello", {responseType: "text"})
  }
}
