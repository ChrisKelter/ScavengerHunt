export class Configuration {
  constructor(
    readonly id: number,
    public challengeActivated: boolean,
  public minScore: number,
  public maxScore: number,
  public timestepMinutes: number,
  public schnatz: number,
  ) {
  }
}
