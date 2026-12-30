import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Subscription } from 'rxjs';
import { EditManufacturerDialogData } from '../edit-manufacturer-dialog/edit-manufacturer-dialog-data';
import { EditManufacturerDialogComponent } from '../edit-manufacturer-dialog/edit-manufacturer-dialog.component';
import { ManufacturersService } from '../monitoring-services/manufacturers/manufacturers.service';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { SignalRService } from '../services/signal-r/signal-r.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { GetManufacturerDetails } from './get-manufacturer-details';
import { PutManufacturer } from './put-manufacturer';

const STANDARD_PAGE_SIZES: number[] = [1, 5, 10, 15, 20, 50, 100, 200, 500];
const DEFAULT_PAGE_SIZE = 15;

@Component({
  selector: 'app-manufacturers',
  templateUrl: './manufacturers.component.html',
  styleUrls: ['./manufacturers.component.scss'],
  providers: [
    ManufacturersService
  ]
})
export class ManufacturersComponent implements OnInit, OnDestroy {
  @ViewChild(MatSort, { static: true }) sort: MatSort;
  @ViewChild(MatPaginator, { static: true }) paginator: MatPaginator;
  public selectedManufacturer: GetManufacturerDetails = null;
  public displayedColumns: string[] = ['name'];
  public manufacturers: MatTableDataSource<GetManufacturerDetails>;
  private _allManufacturers: GetManufacturerDetails[] = [];
  public pageSizes = STANDARD_PAGE_SIZES;
  public searchText = "";
  private _initSubscriptions = new Subscription();

  constructor(
    private _authenticationService: AuthenticationService,
    private _snackBarService: SnackBarService,
    private _editManufacturerDialog: MatDialog,
    private _signalRService: SignalRService,
    private _manufacturersService: ManufacturersService,
    private _zone: NgZone,
    private _httpClient: HttpClient
  ) {
  }

  private updateList() {
    if (this.searchText !== null && this.searchText.length > 0) {
      const substring = this.searchText.toLowerCase();
      const filteredManufacturers = this._allManufacturers.filter((_manufacturer: GetManufacturerDetails) => _manufacturer.name.toLowerCase().includes(substring));
      this.manufacturers = new MatTableDataSource<GetManufacturerDetails>(filteredManufacturers);
    } else {
      this.manufacturers = new MatTableDataSource<GetManufacturerDetails>(this._allManufacturers);
    }
    this.manufacturers.sort = this.sort;
    this.manufacturers.sort.active = "title";
    this.manufacturers.sort.direction = "asc";
    this.paginator.pageSize = DEFAULT_PAGE_SIZE;
    this.manufacturers.paginator = this.paginator;

    // Update the page sizes that are available to exclude items that are too big and to include all items.
    this.pageSizes = STANDARD_PAGE_SIZES.filter((_pageSize: number) => _pageSize < this._allManufacturers.length).concat(this._allManufacturers.length);
  }

  ngOnInit(): void {
    this._initSubscriptions.add(this._manufacturersService.allManufacturers.subscribe((_allManufacturers: GetManufacturerDetails[]) => {
      this._allManufacturers = _allManufacturers;
      this.updateList();
    }));
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
  }

  public onSearchChange() {
    this.updateList();
  }

  private addManufacturer(manufacturer: GetManufacturerDetails) {
    this.deleteManufacturer(manufacturer.id);
    this._allManufacturers = this._allManufacturers.concat(manufacturer);
  }

  private deleteManufacturer(id: number) {
    this._allManufacturers = this._allManufacturers.filter((_manufacturer: GetManufacturerDetails) => _manufacturer.id !== id);
  }

  private updateManufacturer(manufacturer: GetManufacturerDetails) {
    this.addManufacturer(manufacturer);
  }

  public get isAuthenticated(): boolean {
    return this._authenticationService.isAuthenticated;
  }

  onNewClick() {
    const editManufacturerDialogData: EditManufacturerDialogData = {
      manufacturer: null,
      buttonName: "Create"
    };
    const matDialogRef: MatDialogRef<EditManufacturerDialogComponent> = this._editManufacturerDialog.open(EditManufacturerDialogComponent, {
      height: '200px',
      width: '450px',
      data: editManufacturerDialogData
    });

    const dialogSubscription = new Subscription();
    dialogSubscription.add(matDialogRef.afterClosed().subscribe((putManufacturer: PutManufacturer) => {
      dialogSubscription.unsubscribe();

      if (putManufacturer !== null) {
        this._httpClient.post<GetManufacturerDetails>("/api/manufacturers", putManufacturer).toPromise().then((_manufacturer: GetManufacturerDetails) => {
          this._zone.run(() => {
            this.addManufacturer(_manufacturer);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }));
  }

  onEditClick() {
    if (this.selectedManufacturer !== null) {
      const editManufacturerDialogData: EditManufacturerDialogData = {
        manufacturer: this.selectedManufacturer,
        buttonName: "Update"
      };
      const matDialogRef: MatDialogRef<EditManufacturerDialogComponent> = this._editManufacturerDialog.open(EditManufacturerDialogComponent, {
        height: '200px',
        width: '450px',
        data: editManufacturerDialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((putManufacturer: PutManufacturer) => {
        dialogSubscription.unsubscribe();

        this._httpClient.put<GetManufacturerDetails>(`/api/manufacturers/${this.selectedManufacturer.id}`, putManufacturer).toPromise().then((_manufacturer: GetManufacturerDetails) => {
          this._zone.run(() => {
            this.addManufacturer(_manufacturer);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }));
    }
  }

  onRowClick(manufacturer: GetManufacturerDetails) {
    this.selectedManufacturer = this.selectedManufacturer === manufacturer ? null : manufacturer;
  }

  onDeleteClick() {
    if (this.selectedManufacturer !== null) {
      if (confirm(`Confirm delete of manufacturer '${this.selectedManufacturer.name}'?`)) {
        this._httpClient.delete(`/api/manufacturers/${this.selectedManufacturer.id}`).toPromise().then(() => {
          this._zone.run(() => {
            this.deleteManufacturer(this.selectedManufacturer.id);
            this.updateList();
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }
  }
}
