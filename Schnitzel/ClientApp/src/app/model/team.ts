import {TeamStatus} from "./teamStatus";

export class Team {
  constructor(
    readonly id: string,
    public name: string,
    public accessCode: string,
    public members: string[],
    public status: TeamStatus
  ) {
  }
}
