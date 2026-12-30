import { Injectable } from '@angular/core';
import * as SignalR from "@microsoft/signalr";
import { Promise } from 'es6-promise';
import { BehaviorSubject } from "rxjs";
import { GetMonitor } from '../../admin/monitors/get-monitor';
import { GetCardSetDetails } from '../rest/card-set/get-card-set-details';
import { SnackBarService } from '../snack-bar/snack-bar.service';

/**
 * Represents a singleton service that maintains a signal-r connection to the server, tracks the connection ID and provides strongly-typed
 * methods for all of the connection events.
 * */
@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  public readonly connection = new SignalR.HubConnectionBuilder().withUrl("/hub").build();
  public readonly connectionId = new BehaviorSubject<string | null>(null);

  constructor(
    private _snackBarService: SnackBarService
  ) {
  }

  public start(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      if (this.connection.state === SignalR.HubConnectionState.Connected) {
        resolve();
      } else {
        this.connection.start().then(() => {
          this.connectionId.next(this.connection.connectionId);
          this._snackBarService.show(`SignalR connected.`);
          resolve();
        }, (reason: any) => {
          this._snackBarService.show(`SignalR rejected while starting. '${reason.message}'.`);
          this.connectionId.next(null);
          reject();
        }).catch(err => {
          this._snackBarService.show(`SignalR faulted while starting '${err}'.`);
          this.connectionId.next(null);
          reject();
        });
      }
    });
  }

  /**
   * Registers a method on the ImageUpdated event.
   * @param method - The method to process the image-updated event.  The method receives the image-id but not the contents of the image.
   * The contents of the image must be retrieved separately.
   */
  public onImageUpdated(method: (imageId: number) => void) {
    this.connection.on("ImageUpdated", (imageId: number) => method(imageId));
  }
  public offImageUpdated() {
    this.connection.off("ImageUpdated");
  }

  public onCardSetUpdated(method: (getCardSet: GetCardSetDetails) => void) {
    this.connection.on("CardSetUpdated", (_getCardSet: GetCardSetDetails) => method(_getCardSet));
  }
  public offCardSetUpdated() {
    this.connection.off("CardSetUpdated");
  }

  public onCardSetDeleted(method: (cardSetGuid: string) => void) {
    this.connection.on("CardSetDeleted", (cardSetGuid: string) => method(cardSetGuid));
  }
  public offCardSetDeleted() {
    this.connection.off("CardSetDeleted");
  }

  public onSessionRemoved(method: (connectionId: string) => void) {
    this.connection.on("SessionRemoved", (_connectionId: string) => method(_connectionId));
  }
  public offSessionRemoved() {
    this.connection.off("SessionRemoved");
  }

  public onSessionAdded(method: (connectionId: string) => void) {
    this.connection.on("SessionAdded", (_connectionId: string) => method(_connectionId));
  }
  public offSessionAdded() {
    this.connection.off("SessionAdded");
  }

  public onMonitorRemoved(method: (connectionId: string) => void) {
    this.connection.on("MonitorRemoved", (connectionId: string) => method(connectionId));
  }
  public offMonitorRemoved() {
    this.connection.off("MonitorRemoved");
  }

  public onMonitorAdded(method: (monitor: GetMonitor) => void) {
    this.connection.on("MonitorAdded", (monitor: GetMonitor) => method(monitor));
  }
  public offMonitorAdded() {
    this.connection.off("MonitorAdded");
  }
}
