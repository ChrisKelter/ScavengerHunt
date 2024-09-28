import { Injectable } from '@angular/core';
import {AbstractApiService, ApiService} from "./api.service";
import {Observable} from "rxjs";
import {Configuration} from "../model/configuration";

@Injectable({
  providedIn: 'root'
})
export class ConfigurationService extends AbstractApiService {

  constructor(private apiService: ApiService) {
    super('/configuration');
  }

  public load(): Observable<Configuration> {
    return this.apiService.get(this.endpoint());
  }

  public update(config: Configuration): Observable<Configuration> {
    return this.apiService.put(this.endpoint(), config);
  }

  public resetGame(): Observable<void> {
    return this.apiService.delete(this.endpoint());
  }
}
