import {UserRole} from "./UserRole";

export class User {
  constructor(public username: string,
              public firstName: string,
              public lastName: string,
              public email: string,
              public mobile: string,
              public subject: any,
              public roles: UserRole[],
              public enabled: boolean) {
  }
}

