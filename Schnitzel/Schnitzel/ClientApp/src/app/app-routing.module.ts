import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {UserRole} from "./model/userRole";
import {RouterModule, Routes} from "@angular/router";
import {ProtectedGuard, PublicGuard} from "ngx-auth";
import {ProtectedRoleGuard} from "./authentication/protected-role.guard";




const adminRoles: UserRole[] = [
  UserRole.Admin,
  UserRole.User
];

const userRoles: UserRole[] = [
  UserRole.User
]

const routes: Routes = [
  { path: 'secured', component: SecuredComponent, canActivate: [ProtectedGuard], canActivateChild: [ProtectedGuard], children: [
      {path: '', component: WelcomeComponent},
      {path: 'admin', component: AdminComponent, canActivate: [ProtectedRoleGuard], canActivateChild:[ProtectedRoleGuard], data: {roles: adminRoles}, children: [
          {path: 'user', component: UserManagementComponent, data: {roles: adminRoles}},
          {path: 'driving-schools', component: DrivingSchoolManagementComponent, data: {roles: adminRoles}},
          {path: 'driving-license', component: DrivingLicenseManagementComponent, data: {roles: adminRoles}},
          {path: 'ratings', component: AdminRatingComponent, data: {roles: adminRoles}}
        ]},
      {path: 'driving-school/:id', component: DrivingSchoolDetailComponent, canActivate: [ProtectedRoleGuard], data: {roles: adminRoles}},
      {path: 'driving-license/:id', component: DrivingLicenseDetailComponent, canActivate: [ProtectedRoleGuard], data: {roles: adminRoles}},
      {path: 'user-profile', component: UserProfileComponent, canActivate: [ProtectedRoleGuard], data: {roles: userRoles}}
    ]},
  { path: 'login', component: LoginComponent, canActivate: [PublicGuard]},
  { path: 'registration', component: RegistrationComponent},
  { path: 'password-reset', component: PasswordResetComponent},
  { path: 'password-reset/:id/:token', component: PasswordResetComponent},
  { path: 'confirm-email/:id/:token', component: ConfirmEmailComponent},
  { path: '', component: LandingpageComponent},
  {path: 'access-denied', component: AccessDeniedComponent},
  {path: 'not-found', component: NotFoundComponent},
  {path: 'datenschutz', component: DatapolicyComponent },
  {path: '**', redirectTo: 'not-found'}  // all paths which are not defined redirect to not found page
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
