export class milestone {
  constructor(
    public id: string,
    public active: boolean,
    public points: number,
    public description: string,
    public milestoneStart: Date,
    public milestoneFinish: Date,
    public createObjectDateTime: Date,
    public updateObjectDateTime: Date
  ) {
  }
}
