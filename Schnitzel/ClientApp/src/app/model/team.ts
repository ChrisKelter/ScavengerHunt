import {UserRole} from "./userRole";
import {GenderType} from "./generType";

export class Team {
  constructor(
    public id: string,
    public name: string,
    public accessCode: string,
    public members: string[],
  ) {
  }
}
