import {Injectable} from '@angular/core';
import {HttpClient} from "@angular/common/http";
import {Place} from "../model/Place";
import {Observable} from "rxjs";
import {AllSubject} from "../model/Subject";

@Injectable({
  providedIn: 'root'
})
export class PlaceService {

  constructor(private http:HttpClient) { }

  private readonly base = "/api/admin/place";

  loadAll(): Observable<Place[]> {
    return this.http.get<Place[]>(this.base)
  }

  save(place: Place): Observable<Place> {
    if(place.subject?.id === AllSubject.id) place.subject = null
    return this.http.post<Place>(this.base, place)
  }

  delete(id: string) :Observable<any>{
    return this.http.delete(this.base, {params: {id}})
  }
}
