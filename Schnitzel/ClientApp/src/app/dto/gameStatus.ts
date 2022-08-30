export class GameStatus {
  constructor(
    public found: PlaceCaptureDto[],
    public notFound: PlaceDto[]) {
  }
}
export class PlaceCaptureDto {
  constructor(
    public name: string,
    public description: string) {
  }
}

export class PlaceDto {
  constructor(
    public name: string,
    public description: string,
    public points: number,
    public coordinates: any,
    public date: Date) {
  }
}
