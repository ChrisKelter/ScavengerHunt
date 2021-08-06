export class ChallengeStatus {
  constructor(
    readonly currentName: string | null,
    readonly currenDescription: string | null,
    readonly completedPlaces: string[],
    readonly total: number,
    readonly isCompleted: boolean
  ) {
  }
}
