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
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
