export class ScoreBoardEntry {
  constructor(
    readonly team: string,
    readonly score: number,
    public place: number = 0
  ) {
  }
}

