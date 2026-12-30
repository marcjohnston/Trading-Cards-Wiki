import { Component, OnInit, ViewChild, ElementRef, NgZone } from '@angular/core';
import * as html2pdf from 'html2pdf.js';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';

@Component({
  selector: 'app-rest-api',
  templateUrl: './rest-api.component.html',
  styleUrls: ['./rest-api.component.scss']
})
export class RestApiComponent implements OnInit {
  @ViewChild("apiTable", { static: true }) private _tableElementRef: ElementRef;

  constructor(
    private _snackBarService: SnackBarService,
    private _zone: NgZone
  ) { }

  ngOnInit(): void {
  }

  sendPdf() {
    this._zone.run(() => {
      this._snackBarService.open("Generating PDF ...");

      var element = this._tableElementRef.nativeElement;
      var opt = {
        margin: [10, 10, 10, 10],
        filename: 'TradingCardsWikiApiSummary.pdf',
        image: { type: 'png' },
        html2canvas: {},
        jsPDF: {
          orientation: 'portrait',
        }
      };

      html2pdf().set(opt).from(element).save();

      this._snackBarService.dismiss();
    });
  }
}
