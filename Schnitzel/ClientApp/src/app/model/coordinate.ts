import {LatLng} from "leaflet";

export class Coordinate {
  constructor(
    public latitude: number = 0.0,
    public longitude: number = 0.0
  ) {
  }
}

export function toLatLng(coordinate:Coordinate){
  return new LatLng(coordinate.latitude, coordinate.longitude)
}
