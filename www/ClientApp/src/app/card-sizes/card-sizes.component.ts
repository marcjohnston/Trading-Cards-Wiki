import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Subscription } from 'rxjs';
import { EditCardSizeDialogData } from '../edit-card-size-dialog/edit-card-size-dialog-data';
import { EditCardSizeDialogComponent } from '../edit-card-size-dialog/edit-card-size-dialog.component';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { SignalRService } from '../services/signal-r/signal-r.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { GetCardSize } from './get-card-size';
import { PutCardSize } from './put-card-size';

const STANDARD_PAGE_SIZES: number[] = [1, 5, 10, 15, 20, 50, 100, 200, 500];
const DEFAULT_PAGE_SIZE = 15;

@Component({
  selector: 'app-card-sizes',
  templateUrl: './card-sizes.component.html',
  styleUrls: ['./card-sizes.component.scss']
})
export class CardSizesComponent implements OnInit, OnDestroy {
  @ViewChild(MatSort, { static: true }) sort: MatSort;
  @ViewChild(MatPaginator, { static: true }) paginator: MatPaginator;
  public selectedCardSize: GetCardSize = null;
  public displayedColumns: string[] = ['title', 'widthInInches', 'heightInInches'];
  public cardSizes: MatTableDataSource<GetCardSize>;
  private _allCardSizes: GetCardSize[] = [];
  public pageSizes = STANDARD_PAGE_SIZES;
  public searchText = "";

  constructor(
    private _authenticationService: AuthenticationService,
    private _snackBarService: SnackBarService,
    private _editCardSizeDialog: MatDialog,
    private _signalRService: SignalRService,
    private _zone: NgZone,
    private _httpClient: HttpClient
  ) {
  }
  private updateList() {
    if (this.searchText !== null && this.searchText.length > 0) {
      const substring = this.searchText.toLowerCase();
      const filteredCardSizes = this._allCardSizes.filter((_cardSize: GetCardSize) => _cardSize.title.toLowerCase().includes(substring));
      this.cardSizes = new MatTableDataSource<GetCardSize>(filteredCardSizes);
    } else {
      this.cardSizes = new MatTableDataSource<GetCardSize>(this._allCardSizes);
    }
    this.cardSizes.sort = this.sort;
    this.cardSizes.sort.active = "title";
    this.cardSizes.sort.direction = "asc";
    this.paginator.pageSize = DEFAULT_PAGE_SIZE;
    this.cardSizes.paginator = this.paginator;

    // Update the page sizes that are available to exclude items that are too big and to include all items.
    this.pageSizes = STANDARD_PAGE_SIZES.filter((_pageSize: number) => _pageSize < this._allCardSizes.length).concat(this._allCardSizes.length);
  }

  ngOnInit(): void {
    this._signalRService.start().then(() => {
      this._signalRService.connection.on("CardSizeAdded", (cardSize: GetCardSize) => {
        this._zone.run(() => {
          this.addCardSize(cardSize);
          this.updateList();
          this._snackBarService.show("Card-size added.");
        });
      });

      this._signalRService.connection.on("CardSizeDeleted", (cardSizeId: number) => {
        this._zone.run(() => {
          this.deleteCardSize(cardSizeId);
          this.updateList();
          this._snackBarService.show("Card-size deleted.");
        });
      });

      this._signalRService.connection.on("CardSizeUpdated", (cardSize: GetCardSize) => {
        this._zone.run(() => {
          this.updateCardSize(cardSize);
          this.updateList();
          this._snackBarService.show("Card-size updated.");
        });
      });

      this._httpClient.get<GetCardSize[]>("/api/card-sizes").toPromise().then((_cardSizes: GetCardSize[]) => {
        this._zone.run(() => {
          this._allCardSizes = _cardSizes;
          this.updateList();
        });
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  ngOnDestroy() {
    this._signalRService.connection.off("CardSizeAdded");
    this._signalRService.connection.off("CardSizeUpdated");
    this._signalRService.connection.off("CardSizeDeleted");
  }

  public onSearchChange() {
    this.updateList();
  }

  private addCardSize(cardSize: GetCardSize) {
    this.deleteCardSize(cardSize.id);
    this._allCardSizes = this._allCardSizes.concat(cardSize);
  }

  private deleteCardSize(id: number) {
    this._allCardSizes = this._allCardSizes.filter((_cardSize: GetCardSize) => _cardSize.id !== id);
  }

  private updateCardSize(cardSize: GetCardSize) {
    this.addCardSize(cardSize);
  }

  public get isAuthenticated(): boolean {
    return this._authenticationService.isAuthenticated;
  }

  onNewClick() {
    const editCardSizeDialogData: EditCardSizeDialogData = {
      cardSize: null,
      buttonName: "Create"
    };
    const matDialogRef: MatDialogRef<EditCardSizeDialogComponent> = this._editCardSizeDialog.open(EditCardSizeDialogComponent, {
      height: '350px',
      width: '450px',
      data: editCardSizeDialogData
    });

    const dialogSubscription = new Subscription();
    dialogSubscription.add(matDialogRef.afterClosed().subscribe((putCardSize: PutCardSize) => {
      dialogSubscription.unsubscribe();

      if (putCardSize !== null) {
        this._httpClient.post<GetCardSize>("/api/card-sizes", putCardSize).toPromise().then((_cardSize: GetCardSize) => {
          this._zone.run(() => {
            this.addCardSize(_cardSize);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }));
  }

  onEditClick() {
    if (this.selectedCardSize !== null) {
      const editCardSizeDialogData: EditCardSizeDialogData = {
        cardSize: this.selectedCardSize,
        buttonName: "Update"
      };
      const matDialogRef: MatDialogRef<EditCardSizeDialogComponent> = this._editCardSizeDialog.open(EditCardSizeDialogComponent, {
        height: '200px',
        width: '450px',
        data: editCardSizeDialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((putCardSize: PutCardSize) => {
        dialogSubscription.unsubscribe();

        this._httpClient.put<GetCardSize>(`/api/card-sizes/${this.selectedCardSize.id}`, putCardSize).toPromise().then((_cardSize: GetCardSize) => {
          this._zone.run(() => {
            this.addCardSize(_cardSize);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }));
    }
  }

  onRowClick(cardSize: GetCardSize) {
    this.selectedCardSize = this.selectedCardSize === cardSize ? null : cardSize;
  }

  onDeleteClick() {
    if (this.selectedCardSize !== null) {
      if (confirm(`Confirm delete card-size ${this.selectedCardSize.title}?`)) {
        this._httpClient.delete(`/api/card-sizes/${this.selectedCardSize.id}`).toPromise().then(() => {
          this._zone.run(() => {
            this.deleteCardSize(this.selectedCardSize.id);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }
  }
}
