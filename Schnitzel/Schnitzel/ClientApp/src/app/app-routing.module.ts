import { NgModule } from '@angular/core';
import {UserRole} from "./model/userRole";
import {RouterModule, Routes} from "@angular/router";
import {AccessDeniedComponent} from "./view/error/access-denied/access-denied.component";
import {NotFoundComponent} from "./view/error/not-found/not-found.component";




const adminRoles: UserRole[] = [
  UserRole.Admin,
  UserRole.User
];

const userRoles: UserRole[] = [
  UserRole.User
]

const routes: Routes = [
  {path: 'access-denied', component: AccessDeniedComponent},
  {path: 'not-found', component: NotFoundComponent},
  {path: '**', redirectTo: 'not-found'}  // all paths which are not defined redirect to not found page
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
