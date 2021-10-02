import {UserRole} from "./UserRole";
import {Subject} from "./Subject";

export class User {
  constructor(public username: string,
              public firstName: string,
              public lastName: string,
              public email: string,
              public mobile: string,
              public subject: Subject,
              public roles: UserRole[],
              public checked: boolean,
              public enabled: boolean) {
  }
}

