import {Component, OnInit} from '@angular/core';
import * as Leaflet from "leaflet";
import {GameService} from "../../service/game.service";
import {PlaceCaptureDto} from "../../dto/gameStatus";
import {toLatLng} from "../../model/coordinate";


const iconRetinaUrl = 'assets/marker-icon-2x.png';
const iconUrl = 'assets/marker-icon.png';
const shadowUrl = 'assets/marker-shadow.png';
const iconDefault = Leaflet.icon({
  iconRetinaUrl,
  iconUrl,
  shadowUrl,
  iconSize: [25, 41],
  iconAnchor: [12, 41],
  popupAnchor: [1, -34],
  tooltipAnchor: [16, -28],
  shadowSize: [41, 41]
});
Leaflet.Marker.prototype.options.icon = iconDefault;


@Component({
  selector: 'app-map',
  templateUrl: './map.component.html',
  styleUrls: ['./map.component.css']
})
export class MapComponent implements OnInit {

  osMap?: Leaflet.Map;
  foundPlaces: PlaceCaptureDto[] = [];

  constructor(private gameService: GameService) {
  }

  ngOnInit(): void {

  }

  private loadFoundPlaces() {
    this.gameService.load().subscribe(gamestatus => {
      this.foundPlaces = gamestatus.found.sort((a, b) => a.date.localeCompare(b.date))
      console.log(this.foundPlaces)
      this.drawRoute()
    })
  }

  resetMap(): void {
    this.osMap?.setView([47.2640784, 11.3443807], 16.4);
    this.loadFoundPlaces();
  }

  renderMap(): void {
    if (!this.osMap) {
      this.createMap();
    } else {
      this.resetMap();
    }
  }

  private createMap() {
    this.osMap = Leaflet.map("map").setView([47.2640784, 11.3443807], 16.4);
    Leaflet.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
      attribution:
        '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    }).addTo(this.osMap);
    this.osMap.setMinZoom(15)
    this.osMap.setMaxBounds([[47.26300952496216, 11.341538429260256], [47.265091836526146, 11.347954273223879]])
    this.loadFoundPlaces();
  }

  private drawRoute() {
    if (!this.osMap) return;
    if (this.foundPlaces.length < 1) return
    let color = "green";
    let markers = this.foundPlaces.map(p =>
      Leaflet
        .circleMarker(toLatLng(p.coordinates), {color})
        .bindTooltip(p.name)
    )
    Leaflet.featureGroup(markers).addTo(this.osMap)

    if (this.foundPlaces.length < 2) return
    let points = this.foundPlaces.map(p => toLatLng(p.coordinates));
    let polyline = Leaflet.polyline(points, {color,opacity:.5});
    polyline.addTo(this.osMap)
  }
}
