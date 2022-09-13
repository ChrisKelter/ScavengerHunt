export class Configuration {
  constructor(
    public id: string,
    public active: boolean,
    minPoints: number,
    maxPoints: number,
    differencePoints: number,
    inactiveChallengeText: string,
    createObjectDateTime: Date,
    updateObjectDateTime: Date
  ) {
  }
}
