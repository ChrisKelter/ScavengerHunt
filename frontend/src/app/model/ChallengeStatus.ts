import {Status} from "./Status";

export class ChallengeStatus {
  constructor(
    readonly currentName: string | null,
    readonly currentDescription: string | null,
    readonly completedPlaces: string[],
    readonly total: number,
    readonly isCompleted: boolean,
    readonly teamId: string,
    readonly state: Status
  ) {
  }
}
