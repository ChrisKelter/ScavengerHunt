import { Injectable } from '@angular/core';
import {HttpClient} from "@angular/common/http";
import {Observable} from "rxjs";
import {Configuration} from "../model/Configuration";

@Injectable({
  providedIn: 'root'
})
export class ConfigurationService {

  constructor(private http:HttpClient) { }

  private readonly base = "/api/admin/config";

  load(): Observable<Configuration> {
    return this.http.get<Configuration>(this.base)
  }

  save(configuration: Configuration): Observable<Configuration> {
    return this.http.post<Configuration>(this.base, configuration)
  }
}
