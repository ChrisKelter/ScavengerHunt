import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing.module';
import { NotFoundComponent } from './view/error/not-found/not-found.component';
import {MenubarModule} from "primeng/menubar";
import { AccessDeniedComponent } from './view/error/access-denied/access-denied.component';
import { SecuredComponent } from './view/secured/secured.component';
import { AdminComponent } from './view/admin/admin.component';
import {MessageModule} from "primeng/message";
import {MessagesModule} from "primeng/messages";
import {PROTECTED_FALLBACK_PAGE_URI, PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {ACCESS_DENIED_FALLBACK_PAGE_URI, LOGIN_SUCCESS_FALLBACK_PAGE_URI} from "./authentication/tokens";
import { LoginComponent } from './view/public/login/login.component';
import {CardModule} from "primeng/card";
import {InputTextModule} from "primeng/inputtext";
import {ButtonModule} from "primeng/button";
import { RegisterComponent } from './view/public/register/register.component';
import { PasswordResetComponent } from './view/public/password-reset/password-reset.component';
import { ConfirmEmailComponent } from './view/public/confirm-email/confirm-email.component';
import {DropdownModule} from "primeng/dropdown";
import {PasswordModule} from "primeng/password";
import {DividerModule} from "primeng/divider";
import {BrowserAnimationsModule} from "@angular/platform-browser/animations";
import {ProgressSpinnerModule} from "primeng/progressspinner";

@NgModule({
  declarations: [
    AppComponent,
    NotFoundComponent,
    AccessDeniedComponent,
    SecuredComponent,
    AdminComponent,
    LoginComponent,
    RegisterComponent,
    PasswordResetComponent,
    ConfirmEmailComponent,
  ],
  imports: [
    BrowserAnimationsModule,
    BrowserModule.withServerTransition({appId: 'ng-cli-universal'}),
    HttpClientModule,
    FormsModule,
    AppRoutingModule,
    MenubarModule,
    MessageModule,
    MessagesModule,
    CardModule,
    InputTextModule,
    ReactiveFormsModule,
    ButtonModule,
    DropdownModule,
    PasswordModule,
    DividerModule,
    ProgressSpinnerModule,
  ],
  providers: [
    {provide: PROTECTED_FALLBACK_PAGE_URI, useValue: '/secured'},
    {provide: PUBLIC_FALLBACK_PAGE_URI, useValue: '/login'},
    {provide: ACCESS_DENIED_FALLBACK_PAGE_URI, useValue: '/access-denied'},
    {provide: LOGIN_SUCCESS_FALLBACK_PAGE_URI, useValue: '/secured'},
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
