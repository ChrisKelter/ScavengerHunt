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
import { PlaceComponent } from './secured/admin/place/place.component';
import {InputTextModule} from "primeng/inputtext";
import {ButtonModule} from "primeng/button";
import {CardModule} from "primeng/card";
import { ChallengeComponent } from './secured/challenge/challenge.component';
import {MenubarModule} from "primeng/menubar";
import {ToolbarModule} from "primeng/toolbar";

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    RegisterComponent,
    SecuredComponent,
    HelloComponent,
    MenuComponent,
    AdminComponent,
    PlaceComponent,
    ChallengeComponent
  ],
  imports: [
    AuthModule,
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule,
    InputTextModule,
    ButtonModule,
    CardModule,
    MenubarModule,
    ToolbarModule
  ],
  providers: [
    {provide: PROTECTED_FALLBACK_PAGE_URI, useValue: '/secured'},
    {provide: PUBLIC_FALLBACK_PAGE_URI, useValue: '/login'},
    {provide: AUTH_SERVICE, useClass: AuthenticationService},
  ], bootstrap: [AppComponent]
})
export class AppModule {
}
