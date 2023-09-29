import {jsPDF} from "jspdf";


export function createHeader(doc:jsPDF){
  const logo = new Image()
  logo.src = 'assets/natwi_logo_black.png'
  doc.setFontSize(15);
  doc.setTextColor(40);
  doc.addImage(logo, 'png', 15, 15, 72,32)
  doc.text("Campus Technik Challenge", 15 + 90, 40)
}
