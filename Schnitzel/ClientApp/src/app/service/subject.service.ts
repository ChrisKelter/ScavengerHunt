import { Injectable } from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";
import {Observable} from "rxjs";
import {Subject} from "../model/subject";
import {HttpParams} from "@angular/common/http";

@Injectable({
  providedIn: 'root'
})
export class SubjectService extends AbstractApiService {

  constructor(private apiService: ApiService) {
    super('/subject')
  }

  loadAll():Observable<Subject[]>{
    return this.apiService.get(this.endpoint())
  }

  create(subject: Subject): Observable<Subject> {
    return this.apiService.post(this.endpoint(), subject)
  }

  update(subject: Subject): Observable<Subject> {
    return this.apiService.put(this.endpoint(), subject)
  }

  remove(subject: Subject): Observable<any> {
    const params = new HttpParams()
      .append('id', subject.id)
    return this.apiService.delete(this.endpoint(), params)
  }
}
