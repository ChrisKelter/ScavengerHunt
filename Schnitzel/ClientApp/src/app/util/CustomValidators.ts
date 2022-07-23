import {AbstractControl, AsyncValidatorFn, ValidatorFn} from "@angular/forms";
import {UserService} from "../service/user.service";
import {Observable, of, pipe} from "rxjs";
import {catchError, map} from "rxjs/operators";

export class CustomValidators {
  static passwordConfirming(): ValidatorFn {
    return (c: AbstractControl): { password: any } | null => {
      if (c.get('password')?.value !== c.get('passwordConfirm')?.value) {
        return {password: true};
      }
      return null;
    }
  }

  static usernameNotTaken(userService: UserService): AsyncValidatorFn  {
    return (c: AbstractControl): Observable<{usernameTaken: any} | null > => {
      return userService.checkUsernameNotTaken(c.value).pipe(map(
        res => { return res ? null : {usernameTaken : true}; },
      ), catchError(() => { return of(null)}));
    }
  }
}
