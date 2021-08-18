export class Team {
  constructor(
    readonly id: string,
    public name: string = "",
    public subject: String,
    public users: String[]
  ) {
  }
}
