import {Coordinate} from "../model/coordinate";

export class GameStatus {
  constructor(
    public found: PlaceCaptureDto[],
    public notFound: PlaceDto[]) {
  }
}

export class PlaceCaptureDto {
  constructor(
    public name: string,
    public description: string,
    public coordinates: Coordinate,
    public points: number,
    public date: string) {
  }
}

export class PlaceDto {
  constructor(
    public name: string,
    public description: string,
    public points: number,
    public coordinates: Coordinate,
    public date: Date) {
  }
}

export interface FoundPlace {
  name: string,
  description: string
}
