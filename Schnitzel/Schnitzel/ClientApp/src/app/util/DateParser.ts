export class DateParser {
  static ConvertToDateObject(d: string): Date {
    const dlist = d.split('.');
    return new Date(Date.UTC(Number(dlist[2]), Number(dlist[1])-1, Number(dlist[0])));
  }

  static ConvertForInput(d: Date): string {
    return String(d.getDate()).padStart(2, '0') + "." + String(d.getMonth()+1).padStart(2, '0') + "." + String(d.getFullYear())
  }
}
