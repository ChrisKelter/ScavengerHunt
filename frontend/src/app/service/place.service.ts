import { Injectable } from '@angular/core';
import {HttpClient} from "@angular/common/http";
import {Place} from "../model/Place";
import {Observable} from "rxjs";

@Injectable({
  providedIn: 'root'
})
export class PlaceService {

  constructor(private http:HttpClient) { }

  loadAll(): Observable<Place[]> {
    return this.http.get<Place[]>("/api/admin/place")
  }
}
