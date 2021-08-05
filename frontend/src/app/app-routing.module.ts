import {NgModule} from '@angular/core';
import {RouterModule, Routes} from '@angular/router';
import {LoginComponent} from "./public/login/login.component";
import {ProtectedGuard} from "ngx-auth";
import {AppComponent} from "./app.component";
import {HelloComponent} from "./secured/hello/hello.component";
import {SecuredComponent} from "./secured/secured.component";

const routes: Routes = [

  {path: 'login', component: LoginComponent},
  {
    path: 'secured', component: SecuredComponent, canActivate: [ProtectedGuard], canActivateChild: [ProtectedGuard],
    children: [
      {path: 'hello', component: HelloComponent},
      {path: '', redirectTo: 'hello', pathMatch: 'full'}
    ]
  },
  {path: '', redirectTo: 'secured', pathMatch: 'full'}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {
}
