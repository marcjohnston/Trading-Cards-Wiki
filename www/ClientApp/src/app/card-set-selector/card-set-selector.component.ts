import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { CardSetSelectorData } from './card-set-selector-data';
import { GetRelease } from '../release/get-release';
import { HttpClient } from '@angular/common/http';
import { GetCardSet } from '../release/get-card-set';

@Component({
  selector: 'app-card-set-selector',
  templateUrl: './card-set-selector.component.html',
  styleUrls: ['./card-set-selector.component.scss']
})
export class CardSetSelectorComponent implements OnInit {
  public cardSets: GetCardSet[];
  public releaseTitle: string;
  public selectedCardSetId: number | null;
  public displayedColumns: string[] = ['cardCount', 'title', 'size', 'image', 'numbering', 'numberOfCards', 'imageCount'];

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: CardSetSelectorData,
    private _httpClient: HttpClient,
    private _selfDialog: MatDialogRef<CardSetSelectorComponent>
  ) {
  }

  ngOnInit() {
    this._httpClient.get<GetRelease>(`/api/releases/${this.data.releaseId}`).toPromise().then((release: GetRelease) => {
      this.cardSets = release.cardSets.filter((_cardSet: GetCardSet) => _cardSet.guid !== this.data.excludeCardSetGuid);
      this.releaseTitle = release.title;
    });
  }

  onRowClick(cardSetId: number) {
    this.selectedCardSetId = cardSetId;
  }

  onOkClick() {
    this._selfDialog.close(this.selectedCardSetId);
  }

  onNewClick() {
    this._selfDialog.close(null);
  }

  onCancelClick() {
    this._selfDialog.close(undefined);
  }
}
