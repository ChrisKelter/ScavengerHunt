import {UserRole} from "./UserRole";

export class User {
  constructor(public username: string, public roles: UserRole[], public enabled: boolean) {
  }
}

