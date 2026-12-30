import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { CardFlipperDialogData } from '../card-flipper-dialog/card-flipper-dialog-data';
import { CardFlipperDialogComponent } from '../card-flipper-dialog/card-flipper-dialog.component';
import { DataUrlConverter } from '../modules/data-url-converter/data-url-converter.module';
import { MissingBitmapImageService } from '../services/missing-bitmap-image/missing-bitmap-image.service';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { GetCard } from '../services/rest/card-set/get-card';
import { GetCardFace } from '../services/rest/card-set/get-card-face';
import { GetCardSetDetails } from '../services/rest/card-set/get-card-set-details';
import { GetImage } from '../services/rest/card-set/get-image';
import { PostCardSet } from '../services/rest/card-sets/post-card-set';
import { BitmapFormatIdEnum } from '../services/rest/image/bitmap-format-id-enum';
import { SignalRService } from '../services/signal-r/signal-r.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';

const imagesPixelsPerInch = 90; // This constant determine how wide the card images are on the screen.

@Component({
  selector: 'app-card-set',
  templateUrl: './card-set.component.html',
  styleUrls: ['./card-set.component.scss']
})
export class CardSetComponent implements OnInit, OnDestroy {
  public cardSet: GetCardSetDetails = null;
  public guid: string | null = null;  // The guid will be null until the it is retrieved from the route.
  public dataUrls: Map<number, string> = new Map(); // When images arrive from the controller, the image data is stored here.
  private _releaseId: number | null = null; // Tracks the parent release of the card-set.  If the card-set is deleted, the route is changed.
  private _initSubscriptions = new Subscription();

  constructor(
    public authenticationService: AuthenticationService,
    private _router: Router,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _signalRService: SignalRService,
    private _missingBitmapImageService: MissingBitmapImageService,
    private _activatedRoute: ActivatedRoute,
    private _authenticationService: AuthenticationService,
    private _cardFlipDialog: MatDialog,
    private _zone: NgZone
  ) {
  }

  public onCardClick(card: GetCard) {
    const data: CardFlipperDialogData = {
      title: card.title,
      edgeColor: this.cardSet.edgeColor,
      thicknessInPoints: this.cardSet.thicknessInPoints,
      frontBitmapDataUrls: [ this.dataUrls.get(card.frontFace.images[card.frontFace.defaultFrameIndex].id) ],
      backBitmapDataUrl: this.dataUrls.get(card.backFace.images[card.backFace.defaultFrameIndex].id)
    };
    this._cardFlipDialog.open(CardFlipperDialogComponent, {
      height: '630px',
      width: '550px',
      data
    });
  }

  public get isOwner(): boolean {
    return this.cardSet !== null && this._authenticationService.isAuthenticated && this._authenticationService.currentUser.value.username == this.cardSet.releaseOwnerUserName;
  }

  public onNavigateToRelease() {
    this.navigateToParentRelease();
  }

  public getCardWidth(card: GetCard): number {
    return (card.flippedOrientation ? this.cardSet.size.heightInInches : this.cardSet.size.widthInInches) * imagesPixelsPerInch;
  }

  public getCardHeight(card: GetCard): number {
    return (card.flippedOrientation ? this.cardSet.size.widthInInches : this.cardSet.size.heightInInches) * imagesPixelsPerInch;
  }

  public getCardFaceDataUrlSrc(cardFace: GetCardFace): string | null {
    return cardFace.defaultFrameIndex === null ? null : this.dataUrls.get(cardFace.images[cardFace.defaultFrameIndex].id);
  }

  /**
   * Returns the dataUrl from the missing bitmap image service.  This property is being provided for the component Html.
   */
  public get missingBitmapImage(): string {
    return this._missingBitmapImageService.dataUrl.value
  };

  /**
   * Refresh the images associated with a card-face.  This method is used when the card-set is initially loaded or a refresh of the entire
   * card-set is received.
   * @param cardFace
   */
  private reloadCardFaceImages(cardFace: GetCardFace) {
    // Initiate the call to the REST service.  This is done in a serialized order.
    if (cardFace.defaultFrameIndex !== null) {
      const getImage: GetImage = cardFace.images[cardFace.defaultFrameIndex];
      this._httpClient.get(`/api/images/${getImage.id}/formats/Poster`, { responseType: 'blob' }).toPromise().then((_imageData: Blob) => {
        this.refreshImage(getImage, _imageData);
      });
    }
  }

  /**
   * Refresh the entire card-set when the initial call to load the card-set returns or when an update from signal-r receives a signal that
   * the card-set was updated.
   * @param getCardSet
   */
  private refresh(getCardSet: GetCardSetDetails) {
    this.cardSet = getCardSet;

    // We need to keep track of the parent release id in case the card-set is deleted so that we can navigate the user to the
    // release screen.
    this._releaseId = this.cardSet.releaseId;

    // Now we need to get the images for each card.
    this.cardSet.cards.forEach((_card) => {
      this.reloadCardFaceImages(_card.frontFace);
      this.reloadCardFaceImages(_card.backFace);
    })
  }

  /**
   * Initiates a call to the REST tier to retrieve a specific image.  This method is called from both the refresh of a card-set or a single
   * image.
   * @param getImage
   * @param imageData
   */
  private refreshImage(getImage: GetImage, imageData: Blob) {
    // Convert the image data into a data URL.
    DataUrlConverter.toDataUrl(imageData).then((_dataUrl: string) => {
      this._zone.run(() => {
        this.dataUrls.set(getImage.id, _dataUrl) // Set the map value.
      });
    });
  }

  /**
   * Scans a card-face for a specific image-id that needs to be updated.
   * @param cardFace
   * @param imageId
   */
  private refreshCardFaceById(cardFace: GetCardFace, imageId: number) {
    if (cardFace.defaultFrameIndex !== null) {
      const getImage: GetImage = cardFace.images[cardFace.defaultFrameIndex];
      if (getImage.id === imageId) {
        this._httpClient.get(`/api/images/${getImage.id}/formats/Poster`, { responseType: 'blob' }).toPromise().then((_imageData: Blob) => {
          this.refreshImage(getImage, _imageData);
        });
      }
    }
  }

  /**
   * Refresh a specific image that was updated.  This method is called when the updated event is received from Signal-R.
   * @param imageId
   */
  private refreshImageById(imageId: number) {
    this.cardSet.cards.forEach((_card) => {
      this.refreshCardFaceById(_card.frontFace, imageId);
      this.refreshCardFaceById(_card.backFace, imageId);
    });
  }

  ngOnInit() {
    this._initSubscriptions.add(this._activatedRoute.paramMap.subscribe((paramMap) => {
      // Retrieve the card-set id from the route.
      this.guid = paramMap.get("guid");

      // Start the signal-r service.  This is required for updates.
      this._signalRService.start().then(() => {
        // Attach to the signal-r-message-hub for updates.
        this._signalRService.onCardSetDeleted((_cardSetGuid: string) => {
          // We shouldn't get this push notification if it doesn't belong to our card-set ... but we will check it anyway.
          if (this.guid === _cardSetGuid) {
            this._snackBarService.show(`Card-set was deleted.  Rerouting to release#${this._releaseId}`);
            this.navigateToParentRelease();
          }
        });
        this._signalRService.onCardSetUpdated((_getCardSet: GetCardSetDetails) => {
          // This is a change event where all of the connection Ids are changed.
          this._snackBarService.show(`Card-set was updated.`);

          // If the card-set hasn't even been retrieved yet, skip this update.
          if (this.cardSet !== null) {
            this.refresh(_getCardSet);
          }
        });
        this._signalRService.onImageUpdated((_imageId: number) => {
          this._snackBarService.show(`Image#${_imageId} was updated.`);

          // If the card-set hasn't even been retrieved yet, skip this update.
          if (this.cardSet !== null) {
            this.refreshImageById(_imageId);
          }
        });

        // Send request to get active connections.
        this._httpClient.get<GetCardSetDetails>(`/api/card-sets/${this.guid}`).toPromise().then((getCardSet: GetCardSetDetails) => {
          this.refresh(getCardSet);
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }, () => {
        // The signal-r service rejected or faulted.
        this.navigateToParentRelease();
      });
    }));
  }

  /**
   * Reroute to the parent release for the card-set.  If the parent release is not known, reroute to the releases screen.
   **/
  private navigateToParentRelease() {
    if (this._releaseId !== null) {
      this._zone.run(() => this._router.navigate(['/release/', this._releaseId]));
    } else {
      this._zone.run(() => this._router.navigate(['/releases']));
    }
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
    this._signalRService.offImageUpdated();
    this._signalRService.offCardSetUpdated();
    this._signalRService.offCardSetDeleted();
  }

  onRowClick(card: GetCard) {
    const data: CardFlipperDialogData = {
      title: card.title,
      edgeColor: this.cardSet.edgeColor,
      thicknessInPoints: this.cardSet.thicknessInPoints,
      frontBitmapDataUrls: card.frontFace.images.map((_image: GetImage) => this.dataUrls.get(_image.id)),
      backBitmapDataUrl: this.dataUrls.get(card.backFace.images[0].id)
    };
    this._cardFlipDialog.open(CardFlipperDialogComponent, {
      height: '630px',
      width: '550px',
      data
    });
  }

  onNewClick() {
    // We need to get a card-set ID from the server.
    const postCardSet: PostCardSet = {
      releaseId: this._releaseId
    };

    this._httpClient.post<number>(`/api/card-sets`, postCardSet).toPromise().then((newCardSetId: number) => {
      // Now navigate to the new card-set.  This is running outside of the Angular zone.
      this._zone.run(() => this._router.navigate(['/card-set-designer/', newCardSetId]));      
    });
  }

  onEditClick() {
    this._router.navigate(['/card-set-designer/', this.guid]);
  }

  onDeleteClick() {
    if (confirm(`Confirm delete of card-set ${this.cardSet.title}?`)) {
      this._httpClient.delete(`/api/card-sets/${this.guid}`).toPromise().then(() => {
        this._snackBarService.show("Card-set deleted.");

        // This is running outside of the Angular zone.
        this._zone.run(() => this._router.navigate(['/release/', this._releaseId]));
      }, () => {
        this._snackBarService.show("Delete failed.");
      });
    }
  }
}
