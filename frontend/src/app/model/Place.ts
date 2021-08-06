export class Place {
  constructor(
    public id: number | null = null,
    public name: string,
    public description: string,
    public qr: string,
    public isLast:boolean = false
  ) {
  }
}
