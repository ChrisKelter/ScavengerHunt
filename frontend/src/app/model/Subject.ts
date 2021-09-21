export class Subject {
  constructor(
    public name: string,
    public id: number = -1 * Math.floor(Math.random() *1000)
  ) {
  }
}
