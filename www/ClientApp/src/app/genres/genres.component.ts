import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Subscription } from 'rxjs';
import { EditGenreDialogData } from '../edit-genre-dialog/edit-genre-dialog-data';
import { EditGenreDialogComponent } from '../edit-genre-dialog/edit-genre-dialog.component';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { SignalRService } from '../services/signal-r/signal-r.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { GetGenre } from './get-genre';
import { PutGenre } from './put-genre';

const STANDARD_PAGE_SIZES: number[] = [1, 5, 10, 15, 20, 50, 100, 200, 500];
const DEFAULT_PAGE_SIZE = 15;

@Component({

  selector: 'app-genres',
  templateUrl: './genres.component.html',
  styleUrls: ['./genres.component.scss']
})
export class GenresComponent implements OnInit, OnDestroy {
  @ViewChild(MatSort, { static: true }) sort: MatSort;
  @ViewChild(MatPaginator, { static: true }) paginator: MatPaginator;
  public selectedGenre: GetGenre = null;
  public displayedColumns: string[] = ['title'];
  public genres: MatTableDataSource<GetGenre>;
  private _allGenres: GetGenre[] = [];
  public pageSizes = STANDARD_PAGE_SIZES;
  public searchText = "";

  constructor(
    private _authenticationService: AuthenticationService,
    private _snackBarService: SnackBarService,
    private _editGenreDialog: MatDialog,
    private _signalRService: SignalRService,
    private _zone: NgZone,
    private _httpClient: HttpClient
  ) {
  }

  private updateList() {
    if (this.searchText !== null && this.searchText.length > 0) {
      const substring = this.searchText.toLowerCase();
      const filteredGenres = this._allGenres.filter((_genre: GetGenre) => _genre.title.toLowerCase().includes(substring));
      this.genres = new MatTableDataSource<GetGenre>(filteredGenres);
    } else {
      this.genres = new MatTableDataSource<GetGenre>(this._allGenres);
    }
    this.genres.sort = this.sort;
    this.genres.sort.active = "title";
    this.genres.sort.direction = "asc";
    this.paginator.pageSize = DEFAULT_PAGE_SIZE;
    this.genres.paginator = this.paginator;

    // Update the page sizes that are available to exclude items that are too big and to include all items.
    this.pageSizes = STANDARD_PAGE_SIZES.filter((_pageSize: number) => _pageSize < this._allGenres.length).concat(this._allGenres.length);
  }

  ngOnInit(): void {
    this._signalRService.start().then(() => {
      this._signalRService.connection.on("GenreAdded", (genre: GetGenre) => {
        this._zone.run(() => {
          this.addGenre(genre);
          this.updateList();
          this._snackBarService.show("Genre added.");
        });
      });

      this._signalRService.connection.on("GenreDeleted", (genreId: number) => {
        this._zone.run(() => {
          this.deleteGenre(genreId);
          this.updateList();
          this._snackBarService.show("Genre deleted.");
        });
      });

      this._signalRService.connection.on("GenreUpdated", (genre: GetGenre) => {
        this._zone.run(() => {
          this.updateGenre(genre);
          this.updateList();
          this._snackBarService.show("Genre updated.");
        });
      });

      this._httpClient.get<GetGenre[]>("/api/genres").toPromise().then((_genres: GetGenre[]) => {
        this._zone.run(() => {
          this._allGenres = _genres;
          this.updateList();
        });
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  ngOnDestroy() {
    this._signalRService.connection.off("GenreAdded");
    this._signalRService.connection.off("GenreUpdated");
    this._signalRService.connection.off("GenreDeleted");
  }

  public onSearchChange() {
    this.updateList();
  }

  private addGenre(genre: GetGenre) {
    this.deleteGenre(genre.id);
    this._allGenres = this._allGenres.concat(genre);
  }

  private deleteGenre(id: number) {
    this._allGenres = this._allGenres.filter((_genre: GetGenre) => _genre.id !== id);
  }

  private updateGenre(genre: GetGenre) {
    this.addGenre(genre);
  }

  public get isAuthenticated(): boolean {
    return this._authenticationService.isAuthenticated;
  }

  onNewClick() {
    const editGenreDialogData: EditGenreDialogData = {
      genre: null,
      buttonName: "Create"
    };
    const matDialogRef: MatDialogRef<EditGenreDialogComponent> = this._editGenreDialog.open(EditGenreDialogComponent, {
      height: '200px',
      width: '450px',
      data: editGenreDialogData
    });

    const dialogSubscription = new Subscription();
    dialogSubscription.add(matDialogRef.afterClosed().subscribe((putGenre: PutGenre) => {
      dialogSubscription.unsubscribe();

      if (putGenre !== null) {
        this._httpClient.post<GetGenre>("/api/genres", putGenre).toPromise().then((_genre: GetGenre) => {
          this._zone.run(() => {
            this.addGenre(_genre);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }));
  }

  onEditClick() {
    if (this.selectedGenre !== null) {
      const editGenreDialogData: EditGenreDialogData = {
        genre: this.selectedGenre,
        buttonName: "Update"
      };
      const matDialogRef: MatDialogRef<EditGenreDialogComponent> = this._editGenreDialog.open(EditGenreDialogComponent, {
        height: '200px',
        width: '450px',
        data: editGenreDialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((putGenre: PutGenre) => {
        dialogSubscription.unsubscribe();

        this._httpClient.put<GetGenre>(`/api/genres/${this.selectedGenre.id}`, putGenre).toPromise().then((_genre: GetGenre) => {
          this._zone.run(() => {
            this.addGenre(_genre);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }));
    }
  }

  onRowClick(genre: GetGenre) {
    this.selectedGenre = this.selectedGenre === genre ? null : genre;
  }

  onDeleteClick() {
    if (this.selectedGenre !== null) {
      if (confirm(`Confirm delete genre ${this.selectedGenre.title}?`)) {
        this._httpClient.delete(`/api/genres/${this.selectedGenre.id}`).toPromise().then(() => {
          this._zone.run(() => {
            this.deleteGenre(this.selectedGenre.id);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }
  }
}
