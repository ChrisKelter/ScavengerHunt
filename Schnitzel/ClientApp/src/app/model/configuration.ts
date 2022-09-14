export class Configuration {
  constructor(
    public id: string,
    public active: boolean,
    public minPoints: number,
    public maxPoints: number,
    public differencePoints: number,
    public maxPlayers: number,
    public inactiveChallengeText: string,
    public createObjectDateTime: Date,
    public updateObjectDateTime: Date
  ) {
  }
}
