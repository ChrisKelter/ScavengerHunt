import {Subject} from "./Subject";

export class Place {
  constructor(
    readonly id: string = '_' + (Math.random() + 1).toString(36).substring(7),
    public name: string = "",
    public description: string = "",
    public qr: string = "",
    public isLast: boolean = false,
    public isBonus: boolean = false,
    public subject: Subject | null = null
  ) {
  }
}
