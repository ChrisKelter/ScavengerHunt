import {Subject} from "./Subject";

export class Place {
  constructor(
    readonly id: number,
    public name: string = "",
    public description: string = "",
    public qr: string = "",
    public isLast: boolean = false,
    public subject: Subject = null!
  ) {
  }
}
