import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, NgZone, OnDestroy } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { GetManufacturerDetails } from '../../manufacturers/get-manufacturer-details';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { SignalRService } from '../../services/signal-r/signal-r.service';

@Injectable()
export class ManufacturersService implements OnDestroy {
  public allManufacturers = new BehaviorSubject<GetManufacturerDetails[]>([]);
  constructor(
    private _zone: NgZone,
    private _signalRService: SignalRService,
    private _snackBarService: SnackBarService,
    private _httpClient: HttpClient
  ) {
    this._signalRService.start().then(() => {
      this._signalRService.connection.on("ManufacturerAdded", (manufacturer: GetManufacturerDetails) => {
        this._zone.run(() => {
          this.addManufacturer(manufacturer);
          this._snackBarService.show("Manufacturer added.");
        });
      });

      this._signalRService.connection.on("ManufacturerDeleted", (manufacturerId: number) => {
        this._zone.run(() => {
          this.deleteManufacturer(manufacturerId);
          this._snackBarService.show("Manufacturer deleted.");
        });
      });

      this._signalRService.connection.on("ManufacturerUpdated", (manufacturer: GetManufacturerDetails) => {
        this._zone.run(() => {
          this.updateManufacturer(manufacturer);
          this._snackBarService.show("Manufacturer updated.");
        });
      });

      this._httpClient.get<GetManufacturerDetails[]>("/api/manufacturers").toPromise().then((_manufacturers: GetManufacturerDetails[]) => {
        this._zone.run(() => {
          this.allManufacturers.next(_manufacturers);
        });
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  private addManufacturer(manufacturer: GetManufacturerDetails) {
    this.deleteManufacturer(manufacturer.id);
    this.allManufacturers.next(this.allManufacturers.value.concat(manufacturer));
  }

  private deleteManufacturer(id: number) {
    this.allManufacturers.next(this.allManufacturers.value.filter((_manufacturer: GetManufacturerDetails) => _manufacturer.id !== id));
  }

  private updateManufacturer(manufacturer: GetManufacturerDetails) {
    this.addManufacturer(manufacturer);
  }

  ngOnDestroy() {
    this._signalRService.connection.off("ManufacturerAdded");
    this._signalRService.connection.off("ManufacturerUpdated");
    this._signalRService.connection.off("ManufacturerDeleted");
  }
}
