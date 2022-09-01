import { Injectable } from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";
import {Observable} from "rxjs";
import {Place} from "../model/place";
import {HttpParams} from "@angular/common/http";

@Injectable({
  providedIn: 'root'
})
export class PlaceService extends AbstractApiService {

  constructor(private apiService: ApiService) {
    super('/place')
  }

  loadAll(): Observable<Place[]> {
    return this.apiService.get(this.endpoint())
  }

  create(place: Place): Observable<Place> {
    return this.apiService.post(this.endpoint(), place);
  }

  update(place: Place): Observable<Place> {
    return this.apiService.put(this.endpoint(), place);
  }

  delete(id: string) :Observable<any>{
    const params = new HttpParams()
      .append('id', id);
    return this.apiService.delete(this.endpoint(), params)
  }
}
