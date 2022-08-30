import {Subject} from "./subject";
import {Coordinate} from "./coordinate";

export class Place {
  constructor(
    readonly id: string = '_' + (Math.random() + 1).toString(36).substring(7),
    public name: string = "",
    public coordinates: Coordinate = new Coordinate(),
    public uniquePoints: number = 0,
    public createObjectDateTime: Date = new Date(),
    public updateObjectDateTime: Date = new Date(),
    public subject?: Subject,
  ) {
  }
}
