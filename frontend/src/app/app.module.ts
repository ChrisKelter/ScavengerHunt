import {NgModule} from '@angular/core';
import {BrowserModule} from '@angular/platform-browser';

import {AppRoutingModule} from './app-routing.module';
import {AppComponent} from './app.component';
import {HttpClientModule} from "@angular/common/http";
import {LoginComponent} from './public/login/login.component';
import {FormsModule} from "@angular/forms";
import {RegisterComponent} from './public/register/register.component';
import {AuthenticationService} from "./service/authentication.service";
import {AUTH_SERVICE, AuthModule, PROTECTED_FALLBACK_PAGE_URI, PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import { SecuredComponent } from './secured/secured.component';
import { HelloComponent } from './secured/hello/hello.component';
import { MenuComponent } from './secured/menu/menu.component';
import { AdminComponent } from './secured/admin/admin.component';

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    RegisterComponent,
    SecuredComponent,
    HelloComponent,
    MenuComponent,
    AdminComponent
  ],
  imports: [
    AuthModule,
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule,
  ],
  providers: [
    {provide: PROTECTED_FALLBACK_PAGE_URI, useValue: '/secured'},
    {provide: PUBLIC_FALLBACK_PAGE_URI, useValue: '/login'},
    {provide: AUTH_SERVICE, useClass: AuthenticationService},
  ], bootstrap: [AppComponent]
})
export class AppModule {
}
