import {BrowserModule} from '@angular/platform-browser';
import {NgModule} from '@angular/core';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {HttpClientModule} from '@angular/common/http';
import {AppComponent} from './app.component';
import {AppRoutingModule} from './app-routing.module';
import {NotFoundComponent} from './view/error/not-found/not-found.component';
import {MenubarModule} from "primeng/menubar";
import {AccessDeniedComponent} from './view/error/access-denied/access-denied.component';
import {SecuredComponent} from './view/secured/secured.component';
import {AdminComponent} from './view/admin/admin.component';
import {MessageModule} from "primeng/message";
import {MessagesModule} from "primeng/messages";
import {AUTH_SERVICE, AuthModule, PROTECTED_FALLBACK_PAGE_URI, PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {ACCESS_DENIED_FALLBACK_PAGE_URI, LOGIN_SUCCESS_FALLBACK_PAGE_URI} from "./authentication/tokens";
import {LoginComponent} from './view/public/login/login.component';
import {CardModule} from "primeng/card";
import {InputTextModule} from "primeng/inputtext";
import {ButtonModule} from "primeng/button";
import {RegisterComponent} from './view/public/register/register.component';
import {PasswordResetComponent} from './view/public/password-reset/password-reset.component';
import {ConfirmEmailComponent} from './view/public/confirm-email/confirm-email.component';
import {DropdownModule} from "primeng/dropdown";
import {PasswordModule} from "primeng/password";
import {DividerModule} from "primeng/divider";
import {BrowserAnimationsModule} from "@angular/platform-browser/animations";
import {ProgressSpinnerModule} from "primeng/progressspinner";
import {UserManagementComponent} from './view/admin/user-management/user-management.component';
import {ConfirmPopupModule} from "primeng/confirmpopup";
import {ToastModule} from "primeng/toast";
import {TableModule} from "primeng/table";
import {TagModule} from "primeng/tag";
import {SkeletonModule} from "primeng/skeleton";
import {RippleModule} from "primeng/ripple";
import {DialogModule} from "primeng/dialog";
import {MultiSelectModule} from "primeng/multiselect";
import {AuthenticationService} from "./authentication/authentication.service";
import {AvatarModule} from "primeng/avatar";
import {MenuModule} from "primeng/menu";
import {MenuComponent} from './component/menu/menu.component';
import {ScannerComponent} from "./component/scanner/scanner.component";
import {ZXingScannerModule} from "@zxing/ngx-scanner";
import {WelcomeComponent} from "./view/secured/welcome/welcome.component";
import {PanelModule} from "primeng/panel";
import {QrCodeModule} from "ng-qrcode";
import {PlaceManagementComponent} from './view/admin/place-management/place-management.component';
import {CheckboxModule} from "primeng/checkbox";
import {InputTextareaModule} from "primeng/inputtextarea";
import {ToolbarModule} from "primeng/toolbar";
import {InputNumberModule} from "primeng/inputnumber";
import {SubjectManagementComponent} from './view/admin/subject-management/subject-management.component';
import {GameComponent} from './view/game/game.component';
import {LeafletModule} from "@asymmetrik/ngx-leaflet";
import {ConfirmDialogModule} from "primeng/confirmdialog";
import {ProgressBarModule} from "primeng/progressbar";
import {SidebarModule} from "primeng/sidebar";
import {SearchingComponent} from './view/game/searching/searching.component';
import {FinishedComponent} from './view/game/finished/finished.component';
import {LobbyComponent} from './view/game/lobby/lobby.component';
import {TabViewModule} from "primeng/tabview";
import {PlaceCardComponent} from './component/place-card/place-card.component';
import {InputSwitchModule} from "primeng/inputswitch";
import {ScoreboardComponent} from './component/scoreboard/scoreboard.component';
import { ConfigurationManagementComponent } from './view/admin/configuration-management/configuration-management.component';
import {EditorModule} from "primeng/editor";
import {ToggleButtonModule} from "primeng/togglebutton";
import { MapComponent } from './component/map/map.component';
import { ScoreboardAdminComponent } from './component/scoreboard-admin/scoreboard-admin.component';
import { FeedbackComponent } from './component/feedback/feedback.component';
import { TeamMailComponent } from './component/team-mail/team-mail.component';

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
    UserManagementComponent,
    MenuComponent,
    ScannerComponent,
    WelcomeComponent,
    LobbyComponent,
    PlaceManagementComponent,
    SubjectManagementComponent,
    GameComponent,
    SearchingComponent,
    FinishedComponent,
    PlaceCardComponent,
    ScoreboardComponent,
    ScoreboardAdminComponent,
    ConfigurationManagementComponent,
    MapComponent,
    FeedbackComponent,
    TeamMailComponent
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
        ConfirmPopupModule,
        ToastModule,
        TableModule,
        TagModule,
        SkeletonModule,
        RippleModule,
        DialogModule,
        MultiSelectModule,
        AuthModule,
        AvatarModule,
        MenuModule,
        ZXingScannerModule,
        PanelModule,
        QrCodeModule,
        CheckboxModule,
        InputTextareaModule,
        ToolbarModule,
        InputNumberModule,
        LeafletModule,
        ConfirmDialogModule,
        ProgressBarModule,
        SidebarModule,
        TabViewModule,
        InputSwitchModule,
        EditorModule,
        ToggleButtonModule
    ],
  providers: [
    {provide: PROTECTED_FALLBACK_PAGE_URI, useValue: '/secured'},
    {provide: PUBLIC_FALLBACK_PAGE_URI, useValue: '/login'},
    {provide: ACCESS_DENIED_FALLBACK_PAGE_URI, useValue: '/access-denied'},
    {provide: LOGIN_SUCCESS_FALLBACK_PAGE_URI, useValue: '/secured'},
    {provide: AUTH_SERVICE, useClass: AuthenticationService},
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
}
