import {Injectable} from '@angular/core';
import {HttpClient, HttpParams} from "@angular/common/http";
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

  create(subject: Subject): Observable<Subject> {
    return this.http.post<Subject>('api/admin/subject', subject)
  }

  update(subject: Subject): Observable<Subject> {
    return this.http.put<Subject>('api/admin/subject', subject)
  }

  remove(subject: Subject): Observable<any> {
    const params = new HttpParams()
      .append('id', subject.id)
    return this.http.delete('api/admin/subject', {params})
  }
}
