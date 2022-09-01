import {UserRole} from "./userRole";

export class User {
  constructor(
    public id: string,
    public userName: string,
    public firstName: string,
    public lastName: string,
    public roles: UserRole[],
    public email: string,
    public subjectId: string,
    public password?: string,
    public emailConfirmed?: boolean,
  ) {
  }
}
