import { Injectable } from '@angular/core';
import {HttpClient} from "@angular/common/http";
import {Observable} from "rxjs";
import {Subject} from "../model/Subject";

@Injectable({
  providedIn: 'root'
})
export class SubjectService {

  constructor(private http:HttpClient) { }

  loadAll():Observable<Subject[]>{
    return this.http.get<Subject[]>("api/public/subject")
  }
}
