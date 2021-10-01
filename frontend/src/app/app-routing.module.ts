import {NgModule} from '@angular/core';
import {RouterModule, Routes} from '@angular/router';
import {LoginComponent} from "./public/login/login.component";
import {ProtectedGuard} from "ngx-auth";
import {SecuredComponent} from "./secured/secured.component";
import {AdminComponent} from "./secured/admin/admin.component";
import {AdminGuard} from "./guard/admin-guard.service";
import {PlaceComponent} from "./secured/admin/place/place.component";
import {RegisterComponent} from "./public/register/register.component";
import {ChallengeComponent} from "./secured/challenge/challenge.component";
import {WelcomeComponent} from "./secured/welcome/welcome.component";
import {LobbyComponent} from "./secured/challenge/lobby/lobby.component";
import {FinishedComponent} from "./secured/challenge/finished/finished.component";
import {FindPlaceComponent} from "./secured/challenge/find-place/find-place.component";
import {UserComponent} from "./secured/admin/user/user.component";
import {SubjectComponent} from "./secured/admin/subject/subject.component";
import {ScoreboardComponent} from "./secured/scoreboard/scoreboard.component";
import {PasswordResetComponent} from "./public/password-reset/password-reset.component";
import {ConfigurationComponent} from "./secured/admin/configuration/configuration.component";


const routes: Routes = [

  {path: 'login', component: LoginComponent},
  {path: 'register', component: RegisterComponent},
  {path: 'passwordReset', component: PasswordResetComponent},
  {
    path: 'secured', component: SecuredComponent, canActivate: [ProtectedGuard], canActivateChild: [ProtectedGuard],
    children: [
      {path: 'welcome', component: WelcomeComponent},
      {path: 'scoreboard', component: ScoreboardComponent},
      {path: 'challenge', component: ChallengeComponent, children: [
          {path: 'lobby', component: LobbyComponent},
          {path: 'place', component: FindPlaceComponent},
          {path: 'finished', component: FinishedComponent}
        ]},
      {path: 'admin', component: AdminComponent, canActivate: [AdminGuard], canActivateChild:[AdminGuard], children: [
          {path: 'places', component: PlaceComponent},
          {path: 'users', component: UserComponent},
          {path: 'subjects', component: SubjectComponent},
          {path: 'config', component: ConfigurationComponent},
          {path: '**', redirectTo: 'places'}
        ]},
      {path: '**', redirectTo: 'welcome'}
    ]
  },
  {path: '**', redirectTo: 'secured/admin'},
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})

export class AppRoutingModule {
}
