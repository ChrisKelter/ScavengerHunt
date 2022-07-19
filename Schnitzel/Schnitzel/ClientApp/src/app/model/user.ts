import {UserRole} from "./userRole";
import {GenderType} from "./generType";

export class User {
  constructor(
    public id: string,
    public userName: string,
    public firstName: string,
    public lastName: string,
    public roles: UserRole[],
    public birthday: Date,
    public gender: GenderType,
    public password?: string,
    public emailConfirmed?: boolean
  ) {
  }
}
