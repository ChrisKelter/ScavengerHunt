import {NgModule} from '@angular/core';
import {UserRole} from "./model/userRole";
import {RouterModule, Routes} from "@angular/router";
import {AccessDeniedComponent} from "./view/error/access-denied/access-denied.component";
import {NotFoundComponent} from "./view/error/not-found/not-found.component";
import {SecuredComponent} from "./view/secured/secured.component";
import {ProtectedGuard, PublicGuard} from "ngx-auth";
import {AdminComponent} from "./view/admin/admin.component";
import {ProtectedRoleGuard} from "./authentication/protected-role.guard";
import {LoginComponent} from "./view/public/login/login.component";
import {RegisterComponent} from "./view/public/register/register.component";
import {ConfirmEmailComponent} from "./view/public/confirm-email/confirm-email.component";
import {PasswordResetComponent} from "./view/public/password-reset/password-reset.component";
import {UserManagementComponent} from "./view/admin/user-management/user-management.component";
import {WelcomeComponent} from "./view/secured/welcome/welcome.component";
import {GameComponent} from "./view/game/game.component";
import {SearchingComponent} from "./view/game/searching/searching.component";
import {FinishedComponent} from "./view/game/finished/finished.component";
import {LobbyComponent} from "./view/game/lobby/lobby.component";
import {PlaceManagementComponent} from "./view/admin/place-management/place-management.component";
import {SubjectManagementComponent} from "./view/admin/subject-management/subject-management.component";
import {ScoreboardAdminComponent} from "./component/scoreboard-admin/scoreboard-admin.component";
import {
  ConfigurationManagementComponent
} from "./view/admin/configuration-management/configuration-management.component";
import {FeedbackComponent} from "./component/feedback/feedback.component";


const adminRoles: UserRole[] = [
  UserRole.Admin,
  UserRole.User
];

const userRoles: UserRole[] = [
  UserRole.User
]

const routes: Routes = [
  {
    path: 'secured',
    component: SecuredComponent,
    canActivate: [ProtectedGuard],
    canActivateChild: [ProtectedGuard],
    children: [
      {path: '', component: WelcomeComponent},
      {path: 'welcome', component: WelcomeComponent},
      {path: 'feedback', component: FinishedComponent},
    ],
  },
  {
    path: 'game',
    component: GameComponent,
    canActivate: [ProtectedGuard],
    canActivateChild: [ProtectedGuard],
    children: [
      {path: 'lobby', component: LobbyComponent},
      {path: 'searching', component: SearchingComponent},
      {path: 'finished', component: FinishedComponent}
    ]
  },
  {
    path: 'admin',
    component: AdminComponent,
    canActivate: [ProtectedRoleGuard],
    canActivateChild: [ProtectedRoleGuard],
    data: {roles: adminRoles},
    children: [
      {path: '', component: PlaceManagementComponent, data: {roles: adminRoles}},
      {path: 'place', component: PlaceManagementComponent, data: {roles: adminRoles}},
      {path: 'subject', component: SubjectManagementComponent, data: {roles: adminRoles}},
      {path: 'user', component: UserManagementComponent, data: {roles: adminRoles}},
      {path: 'scoreboard', component: ScoreboardAdminComponent, data: {roles: adminRoles}},
      {path: 'configuration', component: ConfigurationManagementComponent, data: {roles: adminRoles}},
    ]
  },
  {path: 'login', component: LoginComponent, canActivate: [PublicGuard]},
  {path: 'register', component: RegisterComponent},
  {path: 'confirm-email', component: ConfirmEmailComponent},
  {path: 'confirm-email/:id/:token', component: ConfirmEmailComponent},
  {path: 'reset-password', component: PasswordResetComponent},
  {path: 'reset-password/:id/:token', component: PasswordResetComponent},
  {path: 'access-denied', component: AccessDeniedComponent},
  {path: '', redirectTo: '/secured', pathMatch: 'full'},
  {path: '**', component: NotFoundComponent}  // all paths which are not defined show the not found page
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {
}
