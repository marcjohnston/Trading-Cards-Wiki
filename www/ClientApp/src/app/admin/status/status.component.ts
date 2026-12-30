import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { PutStatus } from './put-status';

@Component({
  selector: 'app-status',
  templateUrl: './status.component.html',
  styleUrls: ['./status.component.scss']
})
export class StatusComponent implements OnInit {
  public siteStatus: string | null = null;

  constructor(
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService
  ) {
  }

  ngOnInit() {
    this._httpClient.get(`/api/status`).toPromise().then((status: number) => {
      this.siteStatus = status.toString();
    }, () => {
      this._snackBarService.show("GET /api/status rejected.");
    });
  }

  onSaveClick() {

    const putStatus: PutStatus = {
      mode: Number(this.siteStatus)
    }
    this._httpClient.put(`/api/status`, putStatus).toPromise().then(() => {
      this._snackBarService.show("Status updated.");
    }, () => {
      this._snackBarService.show("Status rejected.");
    });
  }
}
