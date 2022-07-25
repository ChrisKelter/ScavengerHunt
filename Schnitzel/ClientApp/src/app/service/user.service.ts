import { Injectable } from '@angular/core';
import {User} from "../model/user";
import {Observable} from "rxjs";
import {HttpParams} from "@angular/common/http";
import {AbstractApiService, ApiService} from "./api.service";
import {ConfirmEmailRequest} from "../dto/confirmEmailRequest";
import {PasswordResetTokenRequest} from "../dto/passwordResetTokenRequest";
import {PasswordRestRequest} from "../dto/passwordRestRequest";
import {ChangePasswordRequest} from "../dto/changePasswordRequest";
import {UserRole} from "../model/userRole";

@Injectable({
  providedIn: 'root'
})
export class UserService extends AbstractApiService {
  constructor(private apiService: ApiService) {
    super('/user');
  }

  public current(): Observable<User> {
    return this.apiService.get<User>(this.endpoint('/current'));
  }

  public load(username: string): Observable<User> {
    const params = new HttpParams()
      .append('userName', username);
    return this.apiService.get<User>(this.endpoint(), params);
  }

  public all(): Observable<User[]> {
    return this.apiService.get<User[]>(this.endpoint('/all'));
  }

  public checkUsernameNotTaken(username: string): Observable<boolean> {
    const params = new HttpParams()
      .append('userName', username);
    return this.apiService.get<boolean>(this.endpoint('/check-username'), params);
  }

  public registration(user: User): Observable<any> {
    return this.apiService.post(this.endpoint('/registration'), user);
  }

  public confirmEmail(request: ConfirmEmailRequest): Observable<void> {
    return this.apiService.put(this.endpoint('/confirm-email'), request);
  }

  public passwordResetToken(request: PasswordResetTokenRequest): Observable<void> {
    return this.apiService.post(this.endpoint('/reset-password'), request);
  }

  public passwordRest(request: PasswordRestRequest): Observable<void> {
    return this.apiService.put(this.endpoint('/reset-password'), request);
  }

  public updateProfile(user: User): Observable<void> {
    return this.apiService.put(this.endpoint('/current'), user);
  }

  public updateProfileImage(file: Blob): Observable<void> {
    const formData = new FormData();
    formData.append('file', file);
    return this.apiService.put(this.endpoint('/current/image'), formData);
  }

  public changePassword(request: ChangePasswordRequest): Observable<void> {
    return this.apiService.put(this.endpoint('/current/password'), request);
  }

  public remove(user: User): Observable<void> {
    const params = new HttpParams()
      .append('id', user.id);
    return this.apiService.delete(this.endpoint(), params);
  }

  public update(user: User): Observable<void> {
    const params = new HttpParams()
      .append('id', user.id);
    return this.apiService.put(this.endpoint(), user, params);
  }

  public create(user: User): Observable<void> {
    return this.apiService.post(this.endpoint(), user);
  }

  public resendConfirmationMail(user: User): Observable<void> {
    const params = new HttpParams()
      .append('id', user.id);
    return this.apiService.put(this.endpoint('/resend-confirm-email'), null, params);
  }

  public updateRoles(user: User, roles: UserRole[]): Observable<void> {
    const params = new HttpParams()
      .append('id', user.id);
    return this.apiService.put(this.endpoint('/roles'), roles, params);
  }

  public removeCurrent(): Observable<void> {
    return this.apiService.delete(this.endpoint('/current'));
  }
}
