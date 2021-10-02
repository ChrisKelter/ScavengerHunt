import {NgModule} from '@angular/core';
import {BrowserModule} from '@angular/platform-browser';
import {AppRoutingModule} from './app-routing.module';
import {AppComponent} from './app.component';
import {HttpClientModule} from "@angular/common/http";
import {LoginComponent} from './public/login/login.component';
import {FormsModule, ReactiveFormsModule} from "@angular/forms";
import {RegisterComponent} from './public/register/register.component';
import {AuthenticationService} from "./service/authentication.service";
import {AUTH_SERVICE, AuthModule, PROTECTED_FALLBACK_PAGE_URI, PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {SecuredComponent} from './secured/secured.component';
import {MenuComponent} from './secured/menu/menu.component';
import {AdminComponent} from './secured/admin/admin.component';
import {PlaceComponent} from './secured/admin/place/place.component';
import {InputTextModule} from "primeng/inputtext";
import {ButtonModule} from "primeng/button";
import {CardModule} from "primeng/card";
import {ChallengeComponent} from './secured/challenge/challenge.component';
import {MenubarModule} from "primeng/menubar";
import {ToolbarModule} from "primeng/toolbar";
import {TableModule} from "primeng/table";
import {CheckboxModule} from "primeng/checkbox";
import {QRCodeModule} from "angularx-qrcode";
import {InputTextareaModule} from "primeng/inputtextarea";
import {ProgressBarModule} from "primeng/progressbar";
import {DialogModule} from "primeng/dialog";
import {BrowserAnimationsModule} from "@angular/platform-browser/animations";
import {ZXingScannerModule} from "@zxing/ngx-scanner";
import {ScannerComponent} from './scanner/scanner.component';
import {AccordionModule} from "primeng/accordion";
import {LobbyComponent} from './secured/challenge/lobby/lobby.component';
import {WelcomeComponent} from './secured/welcome/welcome.component';
import {ChallengeMenuComponent} from './secured/challenge/challenge-menu/challenge-menu.component';
import {AvatarModule} from 'primeng/avatar';
import {AvatarGroupModule} from 'primeng/avatargroup';
import {SplitButtonModule} from 'primeng/splitbutton';
import {MenuModule} from 'primeng/menu';
import {PanelModule} from "primeng/panel";
import {FinishedComponent} from './secured/challenge/finished/finished.component';
import {FindPlaceComponent} from './secured/challenge/find-place/find-place.component';
import {OverlayPanelModule} from 'primeng/overlaypanel';
import {SidebarModule} from "primeng/sidebar";
import {TabViewModule} from "primeng/tabview";
import {ConfirmDialogModule} from 'primeng/confirmdialog';
import {DropdownModule} from "primeng/dropdown";
import {InjectableRxStompConfig, RxStompService, rxStompServiceFactory} from "@stomp/ng2-stompjs";
import {RxStompConfig} from "./stomp.config";
import {LeafletModule} from "@asymmetrik/ngx-leaflet";
import {ToastModule} from 'primeng/toast';
import {MessagesModule} from 'primeng/messages';
import {MessageModule} from 'primeng/message';
import {SubjectComponent} from './secured/admin/subject/subject.component';
import {UserComponent} from './secured/admin/user/user.component';
import {ConfirmPopupModule} from 'primeng/confirmpopup';
import {SkeletonModule} from 'primeng/skeleton';
import {TagModule} from 'primeng/tag';
import {RippleModule} from "primeng/ripple";
import {MultiSelectModule} from "primeng/multiselect";
import { ScoreboardComponent } from './secured/scoreboard/scoreboard.component';
import { PasswordResetComponent } from './public/password-reset/password-reset.component';
import { ConfigurationComponent } from './secured/admin/configuration/configuration.component';
import {InputNumberModule} from "primeng/inputnumber";
import {ToggleButtonModule} from "primeng/togglebutton";

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    RegisterComponent,
    SecuredComponent,
    MenuComponent,
    AdminComponent,
    PlaceComponent,
    ChallengeComponent,
    ScannerComponent,
    LobbyComponent,
    WelcomeComponent,
    ChallengeMenuComponent,
    FinishedComponent,
    FindPlaceComponent,
    SubjectComponent,
    UserComponent,
    ScoreboardComponent,
    PasswordResetComponent,
    ConfigurationComponent,
  ],
    imports: [
        AuthModule,
        BrowserModule,
        BrowserAnimationsModule,
        AppRoutingModule,
        HttpClientModule,
        FormsModule,
        InputTextModule,
        ButtonModule,
        CardModule,
        MenubarModule,
        ToolbarModule,
        TableModule,
        CheckboxModule,
        QRCodeModule,
        InputTextareaModule,
        ProgressBarModule,
        DialogModule,
        ZXingScannerModule,
        AccordionModule,
        DropdownModule,
        AvatarModule,
        AvatarGroupModule,
        SplitButtonModule,
        MenuModule,
        PanelModule,
        OverlayPanelModule,
        SidebarModule,
        TabViewModule,
        ConfirmDialogModule,
        ReactiveFormsModule,
        LeafletModule,
        ToastModule,
        MessagesModule,
        MessageModule,
        ConfirmPopupModule,
        SkeletonModule,
        TagModule,
        RippleModule,
        MultiSelectModule,
        InputNumberModule,
        ToggleButtonModule
    ],
  providers: [
    {provide: PROTECTED_FALLBACK_PAGE_URI, useValue: '/secured'},
    {provide: PUBLIC_FALLBACK_PAGE_URI, useValue: '/login'},
    {provide: AUTH_SERVICE, useClass: AuthenticationService},
    {provide: InjectableRxStompConfig, useValue: RxStompConfig},
    {provide: RxStompService, useFactory: rxStompServiceFactory, deps: [InjectableRxStompConfig]}
  ], bootstrap: [AppComponent]
})
export class AppModule {
}
