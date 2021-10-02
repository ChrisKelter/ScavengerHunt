import {Injectable} from '@angular/core';
import {HttpClient, HttpParams} from "@angular/common/http";
import {Observable} from "rxjs";
import {User} from "../model/User";

@Injectable({
  providedIn: 'root'
})
export class UserService {

  constructor(private http: HttpClient) { }

  public all(): Observable<User[]> {
    return this.http.get<User[]>('/api/admin/user');
  }

  public create(user: User): Observable<User> {
    return this.http.post<User>('/api/admin/user', user);
  }

  public update(user: User): Observable<User> {
    return this.http.put<User>('/api/admin/user', user);
  }

  public remove(user: User): Observable<any> {
    const params = new HttpParams()
      .append('username', user.username)
    return this.http.delete('/api/admin/user', {params});
  }

  public removeList(user: User[]): Observable<any> {
    const params = new HttpParams()
      .append('usernames', JSON.stringify(user.map(u => u.username)))

    return this.http.delete('/api/admin/user/list', {params})
  }

  public convertUsers(users: User[]): Array<Array<string>> {
    return users.map(u => [u.firstName + ' ' + u.lastName, u.email, u.mobile, u.checked ? "Ja" : ""]);
  }
}
