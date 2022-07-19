import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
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

@NgModule({
  declarations: [
    AppComponent,
    NotFoundComponent,
    AccessDeniedComponent,
    SecuredComponent,
    AdminComponent,
  ],
  imports: [
    BrowserModule.withServerTransition({appId: 'ng-cli-universal'}),
    HttpClientModule,
    FormsModule,
    AppRoutingModule,
    MenubarModule,
    MessageModule,
    MessagesModule,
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
