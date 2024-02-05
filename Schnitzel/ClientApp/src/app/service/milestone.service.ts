import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpParams } from '@angular/common/http';
import { AbstractApiService, ApiService } from './api.service';
import { Milestone } from '../model/milestone';

@Injectable({
  providedIn: 'root'
})
export class MilestoneService extends AbstractApiService {
  constructor(private apiService: ApiService) {
    super('/milestone');
  }

  public getAll(): Observable<Milestone[]> {
    return this.apiService.get<Milestone[]>(this.endpoint('/all'));
  }

  public getById(id: string): Observable<Milestone> {
    return this.apiService.get<Milestone>(this.endpoint(`/${id}`));
  }

  public create(milestone: Milestone): Observable<void> {
    return this.apiService.post<void>(this.endpoint(), milestone);
  }

  public update(milestone: Milestone): Observable<void> {
    return this.apiService.put<void>(this.endpoint(), milestone);
  }

  public delete(id: string): Observable<void> {
    const params = new HttpParams().append('id', id);
    return this.apiService.delete<void>(this.endpoint(), params);
  }

}
