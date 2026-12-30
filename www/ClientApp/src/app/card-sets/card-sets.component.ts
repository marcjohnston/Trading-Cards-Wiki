import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { GetCardSetSummary } from '../services/rest/card-sets/get-card-set-summary';
import { Subscription } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-card-sets',
  templateUrl: './card-sets.component.html',
  styleUrls: ['./card-sets.component.scss']
})
export class CardSetsComponent implements OnInit, OnDestroy {
  public releaseId: number;
  public cardSetSummaries: GetCardSetSummary[];
  public displayedColumns: string[] = ['numberOfCards', 'title', 'size', 'image', 'numbering'];
  private _initSubsriptions = new Subscription();

  constructor(
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _httpClient: HttpClient
  ) {
  }

  private refresh() {
    this._httpClient.get<GetCardSetSummary[]>(`/api/card-sets`).toPromise().then((getCardSetSummaries: GetCardSetSummary[]) => {
      this.cardSetSummaries = getCardSetSummaries;
    });
  }

  ngOnInit() {
    this._initSubsriptions.add(this._activatedRoute.paramMap.subscribe((paramMap) => {
      this.releaseId = parseInt(paramMap.get("releaseId"));
      this.refresh();
    }));
  }

  ngOnDestroy() {
    this._initSubsriptions.unsubscribe();
  }

  onRowClick(cardSetId: number) {
    this._router.navigate(["/card-set/", { id: cardSetId}]);
  }

  onNewClick() {
    this._router.navigate(["/card-set-designer/", { releaseId: this.releaseId }]);
  }
}
