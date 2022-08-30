export class Subject {
  constructor(
    public id: string =  '_' + (Math.random() + 1).toString(36).substring(7),
    public name: string = "",
    public createObjectDateTime: Date = new Date(),
    public updateObjectDateTime: Date = new Date()
  ) {
  }
}
