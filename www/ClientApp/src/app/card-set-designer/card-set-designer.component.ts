import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, NgZone, OnDestroy, OnInit, ViewChild, ElementRef } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { ActivatedRoute, ParamMap, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { CardFlipperDialogData } from '../card-flipper-dialog/card-flipper-dialog-data';
import { CardFlipperDialogComponent } from '../card-flipper-dialog/card-flipper-dialog.component';
import { CardSetSelectorData } from '../card-set-selector/card-set-selector-data';
import { CardSetSelectorComponent } from '../card-set-selector/card-set-selector.component';
import { GetCardSize } from '../card-sizes/get-card-size';
import { EditCardSizeDialogComponent } from '../edit-card-size-dialog/edit-card-size-dialog.component';
import { GetGenre } from '../genres/get-genre';
import { LoggingService } from '../services/logging/logging.service';
import { MissingBitmapImageService } from '../services/missing-bitmap-image/missing-bitmap-image.service';
import { GetCard } from '../services/rest/card-set/get-card';
import { GetCardSetDetails } from '../services/rest/card-set/get-card-set-details';
import { GetImage } from '../services/rest/card-set/get-image';
import { PutCard } from './put-models/put-card';
import { PutCardFace } from './put-models/put-card-face';
import { PutCardSet } from './put-models/put-card-set';
import { PutImage } from './put-models/put-image';
import { PostCardSet } from '../services/rest/card-sets/post-card-set';
import { ImageService } from '../services/rest/image/image-service';
import { SignalRService } from '../services/signal-r/signal-r.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { IdeBitmapImage } from './ide/ide-bitmap-image';
import { IdeCard } from './ide/ide-card';
import { IdeCardFace } from './ide/ide-card-face';
import { IdeImageFrame } from './ide/ide-image-frame';
import { IdeImagePosition } from './ide/ide-image-position';
import { IdeImagePositionCursor } from './ide/ide-image-position-cursor';
import { BacksThenFrontsFirstToLastImagePositionCursor } from './image-sorting/backs-then-fronts-first-to-last-image-position-cursor';
import { BacksThenFrontsLastToFirstImagePositionCursor } from './image-sorting/backs-then-fronts-last-to-first-image-position-cursor';
import { FirstToLastBackThenFrontImagePositionCursor } from './image-sorting/first-to-last-back-then-front-image-position-cursor';
import { FirstToLastFrontThenBackImagePositionCursor } from './image-sorting/first-to-last-front-then-back-image-position-cursor';
import { FrontsThenBacksFirstToLastImagePositionCursor } from './image-sorting/fronts-then-backs-first-to-last-image-position-cursor';
import { FrontsThenBacksLastToFirstImagePositionCursor } from './image-sorting/fronts-then-backs-last-to-first-image-position-cursor';
import { LastToFirstBackThenFrontImagePositionCursor } from './image-sorting/last-to-first-back-then-front-image-position-cursor';
import { LastToFirstFrontThenBackImagePositionCursor } from './image-sorting/last-to-first-front-then-back-image-position-cursor';
import { AutoOrientTask } from './task-queue/auto-orient-task';
import { DeskewTask } from './task-queue/deskew-task';
import { LoadBitmapTask } from './task-queue/load-bitmap-task';
import { RecognizeTextTask } from './task-queue/recognize-text-task';
import { RestoreImageTask } from './task-queue/restore-image-task';
import { RotateImage180Task } from './task-queue/rotate-image-180-task';
import { RotateImageLeftTask } from './task-queue/rotate-image-left-task';
import { RotateImageRightTask } from './task-queue/rotate-image-right-task';
import { TaskQueue } from './task-queue/task-queue';
import { UploadBitmapTask } from './task-queue/upload-bitmap-task';

const defaultImageWidth = 300; // This is the default width for all images.  Due to the designer screen width, we want this fixed at a specific width.
const defaultImageHeight = defaultImageWidth / 2.5 * 3.5; // We are defaulting the images to 2.5"x3.5" until a card-size is chosen.

@Component({
  selector: 'app-card-set-designer',
  templateUrl: './card-set-designer.component.html',
  styleUrls: ['./card-set-designer.component.scss']
})
export class CardSetDesignerComponent implements OnInit, OnDestroy {
  @ViewChild('importNumbers') _importNumbersElementRef: ElementRef;
  private _initSubscriptions = new Subscription();
  private _releaseId: number | null = null; // Will be null until the card-set is loaded.  Only used for the move card to cardset dialog box.
  private _cardSetGuid: string; // This is the guid for the card-set.  It is passed in via the URL.
  private _lastSavedPutCardSetAsJson: string | null = null; // Used to track whether or not there were changes to the card-set.
  public cards: IdeCard[] = [];
  public cardSizes: GetCardSize[] = [];
  public genres: GetGenre[] = [];
  public taskQueue = new TaskQueue(this._snackBarService);
  public orphanedImages: IdeBitmapImage[] = [];
  public isLoaded = false; // Keeps the card-set-table from rendering until completely loaded.
  public readyForSave = false; // Doesn't allow the card-set to be saved until the card-set is loaded and change detection has completed.
  public sortOrder = 0; // This holds the last sort order used for the card-set.  It allows the button to be highlighted.
  public defaultCardIndex: number | null = null; // May be null if there are no cards.
  public widthInPixels = defaultImageWidth; // The image will always consume this width.
  public heightInPixels = defaultImageHeight; // The user may not have selected a card-size.  We are defaulting the image to 2.5"x3.5".
  public numberOfFrontFrames = 1; // Adds and removes columns from table.
  public numberOfBackFrames = 1; // Adds and removes columns from table.
  public frontFramesRange: number[] = [1]; // Set to a range from 1 to the number of front frames for UI rendering.
  public backFramesRange: number[] = [1]; // Set to a range from 1 to the number of back frames for UI rendering.
  public canAppendFrame = true; // Set to true, when a frame can be added to either the front or back face; false, when we have hit the maximum number of frames.
  public canRemoveLastFrontFrame = false; // Set to true, when the last front frame can be removed; false, when it is not allowed.
  public canRemoveLastBackFrame = false; // Set to true, when the last back frame can be removed; false, when it is not allowed.
  public allOrphanedImagesSelected = false; // Set to true, when all orphaned images are selected; false, otherwise.
  public someOrphanedImagesSelected = false; // Set to true, when some orphaned images are selected; false, otherwise.
  public cardSetSizeIsSquare = false; // Set to true, when the selected card-size has a square aspect-ratio; false, otherwise.
  public defaultOrientationIsPortrait = true; // Set to true, when the selected card-size is in portrait mode; false, otherwise;

  public readonly thicknessInPoints = new FormControl("", [Validators.required, Validators.min(1), Validators.max(500)]);
  public readonly autoNumber = new FormControl("");
  public readonly autoNumberFormat = new FormControl("");
  public readonly autoTrim = new FormControl(true);
  public readonly cardSizeId = new FormControl(null); // This is the ID of the card-size.  It cannot be the full object because the cardsizes may not be available when the cardset is loaded.
  public readonly borderContrastPercentage = new FormControl(30);
  public readonly importTitles = new FormControl();
  public readonly numberOfCards = new FormControl();
  public readonly numbering = new FormControl();
  public readonly title = new FormControl("", Validators.required);
  public readonly edgeColor = new FormControl('#cccccc'); // Card flipping animation.
  public readonly parallelOf = new FormControl();

  constructor(
    private _route: ActivatedRoute,
    private _router: Router,
    private _imageService: ImageService,
    private _cardFlipDialog: MatDialog,
    private _snackBarService: SnackBarService,
    private _newCardSizeDialog: MatDialog,
    private _cardSetSelectorDialog: MatDialog,
    private _signalRService: SignalRService,
    private _changeDetectorRef: ChangeDetectorRef,
    private _missingBitmapImageService: MissingBitmapImageService,
    private _loggingService: LoggingService,
    private _zone: NgZone,
    private _httpClient: HttpClient
  ) {
  }

  ngOnDestroy(): void {
    this._loggingService.debugMethodEnter("card-set-designer", "ngOnDestroy");

    this.cards.forEach((_card: IdeCard) => {
      _card.front.imageFrames.forEach((_imageFrame: IdeImageFrame) => {
        _imageFrame.bitmapImage = null;
      });
      _card.back.imageFrames.forEach((_imageFrame: IdeImageFrame) => {
        _imageFrame.bitmapImage = null;
      });
      _card.front.imageFrames = [];
      _card.front = null;
      _card.back.imageFrames = [];
      _card.back = null;
    });
    this.taskQueue.reset();
    this._initSubscriptions.unsubscribe();
    this._signalRService.offCardSetUpdated();
  }

  public frameHasImage(imageFrame: IdeImageFrame): boolean {
    this._loggingService.debugMethodEnter("card-set-designer", "frameHasImage");

    return (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.dataUrl !== null);
  }

  /**
   * Returns the index of this card in the card-set.
   */
  private getCardIndex(card: IdeCard): number {
    this._loggingService.debugMethodEnter("card-set-designer", "getCardIndex");

    return this.cards.findIndex((_card: IdeCard) => _card === card);
  }

  public cardWidthInPixels(card: IdeCard): number | null {
    this._loggingService.debugMethodEnter("card-set-designer", "cardWidthInPixels");

    return card.flippedOrientation ? this.heightInPixels : this.widthInPixels;
  }

  public cardHeightInPixels(card: IdeCard): number | null {
    this._loggingService.debugMethodEnter("card-set-designer", "cardHeightInPixels");

    return card.flippedOrientation ? this.widthInPixels : this.heightInPixels;
  }

  public cardOrientationIsPortrait(card: IdeCard): boolean {
    this._loggingService.debugMethodEnter("card-set-designer", "cardOrientationIsPortrait");

    return (this.defaultOrientationIsPortrait && !card.flippedOrientation) || (!this.defaultOrientationIsPortrait && card.flippedOrientation);
  }

  /**
   * Returns true, if the card not the first card in the card-set; false, otherwise.
   */
  public cardCanMoveUp(card: IdeCard): boolean {
    this._loggingService.debugMethodEnter("card-set-designer", "cardCanMoveUp");

    return this.findCardIndex(card) > 0;
  }

  /**
   * Returns true, if the card is not the last card in the card-set; false, otherwise.
   */
  public cardCanMoveDown(card: IdeCard): boolean {
    this._loggingService.debugMethodEnter("card-set-designer", "cardCanMoveDown");

    return this.findCardIndex(card) < this.cards.length - 1;
  }

  /**
   * Returns the dataUrl from the missing bitmap image service.  This property is being provided for the component Html.
   */
  public get missingBitmapImage(): string {
    this._loggingService.debugMethodEnter("card-set-designer", "missingBitmapImage");

    return this._missingBitmapImageService.dataUrl.value
  };

  /**
   * Exposes whether or not the card-set has unsaved changes for the deactivate guard.
   */
  public get hasUnsavedChanges(): boolean {
    // Generate the put card-set to determine if there are changes.
    this._loggingService.debugMethodEnter("card-set-designer", "hasUnsavedChanges");

    const putCardSetAsJson = this.generatePutCardSetAsJsonForChangeTracking();
    return this.taskQueue.hasChangeTasksQueued || (this._lastSavedPutCardSetAsJson !== putCardSetAsJson);
  }

  ngOnInit() {
    this._loggingService.debugMethodEnter("card-set-designer", "ngOnInit");

    // The loading phase is starting ... render the snackbar
    this._snackBarService.open("Loading ...");

    // Subscribe to the task completed event so that we can update the screen when the task is complete.  Otherwise, the
    // tasks will run without screen update.
    this._initSubscriptions.add(this.taskQueue.taskCompleted.subscribe(() => {
      this._zone.run(() => this._changeDetectorRef.detectChanges());   
    }));

    this._initSubscriptions.add(this._route.paramMap.subscribe((params: ParamMap) => {
      if (params.get('id') === null) {
        this._router.navigate([`/releases`]);
      }
      this._cardSetGuid = params.get('id');

      // Start the signal-r service.  This is required for update events.
      this._signalRService.start().then(() => {
        // The signal-r service started.
        this._signalRService.onImageUpdated((_imageId: number) => {
          const imageFrame: IdeImageFrame | null = this.refreshImageById(_imageId);

          if (imageFrame !== null) {
            this._snackBarService.show(`${imageFrame.bitmapImage.filename} was updated.`);
          }
        });


        //TODO: we still need the card-set updated and the card-set deleted ... sure all of the work is gone ... oh well



        this.retrieveCardSetFromRest();
      }, () => {
        // The signal-r service rejected or faulted.  Reroute back to the card-set.
        this._router.navigate([`/card-set/`, this._cardSetGuid]);
      });
    }));

    // Retrieve the genres from the server.
    this._httpClient.get<GetGenre[]>("/api/genres").toPromise().then((_genres: GetGenre[]) => {
      this.genres = _genres;
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
    });

    // Retrieve the card-sizes from the server.
    this._httpClient.get<GetCardSize[]>("/api/card-sizes").toPromise().then((_cardSizes: GetCardSize[]) => {
      this.cardSizes = _cardSizes;

      // Now that the card-sizes are loaded, we need to check to see if we need to update the card-set card-size.
      this.updateCardSize(this.cardSizeId.value);
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
    });
  }

  private updateCardFaceImageFrames(cardFace: IdeCardFace, numberOfImages: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "updateCardFaceImageFrames");

    // Create more image-frames as needed.
    for (let imageIndex = cardFace.imageFrames.length; imageIndex < numberOfImages; imageIndex++) {
      const imageFrame = new IdeImageFrame(null);
      cardFace.imageFrames.push(imageFrame);
    }

    // Delete extra image-frames as needed.
    while (cardFace.imageFrames.length > numberOfImages) {
      cardFace.imageFrames.pop();
    }
  }

  private refreshFrontFrames() {  
    this.cards.forEach((_card: IdeCard) => {
      this.updateCardFaceImageFrames(_card.front, this.numberOfFrontFrames);
    });
    this.frontFramesRange = this.createRange(this.numberOfFrontFrames);
    this.canAppendFrame = this.numberOfFrontFrames + this.numberOfBackFrames < 5;
    
    // Ensure there is a frame to delete and do not allow less than 1 frame total.
    if (this.numberOfFrontFrames <= 1) {
      this.canRemoveLastFrontFrame = false;
    } else {
      // Do not allow a frame to delete, if there are still images in any of them.
      const frameIndexToRemove = this.numberOfFrontFrames - 1;
      this.canRemoveLastFrontFrame = this.cards.every((_card) => _card.front.imageFrames[frameIndexToRemove].bitmapImage === null);
    }
  }

  private refreshBackFrames() {
    this.cards.forEach((_card: IdeCard) => {
      this.updateCardFaceImageFrames(_card.back, this.numberOfBackFrames);
    });
    this.backFramesRange = this.createRange(this.numberOfBackFrames);
    this.canAppendFrame = this.numberOfFrontFrames + this.numberOfBackFrames < 5;

    // Ensure there is a frame to delete and do not allow less than 1 frame total.
    if (this.numberOfBackFrames <= 1) {
      this.canRemoveLastBackFrame = false;
    } else {
      // Do not allow a frame to delete, if there are still images in any of them.
      const frameIndexToRemove = this.numberOfBackFrames - 1;
      this.canRemoveLastBackFrame = this.cards.every((_card) => _card.back.imageFrames[frameIndexToRemove].bitmapImage === null);
    }
  }

  public removeLastFrontFrame() {
    this._loggingService.debugMethodEnter("card-set-designer", "removeLastFrontFrame");

    if (this.canRemoveLastFrontFrame) {
      this.numberOfFrontFrames--;
      this.refreshFrontFrames();
    }
  }

  public removeLastBackFrame() {
    this._loggingService.debugMethodEnter("card-set-designer", "removeLastBackFrame");

    if (this.canRemoveLastBackFrame) {
      this.numberOfBackFrames--;
      this.refreshBackFrames();
    }
  }

  public appendFrontFrame() {
    this._loggingService.debugMethodEnter("card-set-designer", "appendFrontFrame");

    if (this.canAppendFrame) {
      this.numberOfFrontFrames++;
      this.refreshFrontFrames();
    }
  }

  public appendBackFrame() {
    this._loggingService.debugMethodEnter("card-set-designer", "appendBackFrame");

    if (this.canAppendFrame) {
      this.numberOfBackFrames++;
      this.refreshBackFrames();
    }
  }

  public onTasksPauseAndResumeClick() {
    this._loggingService.debugMethodEnter("card-set-designer", "onTasksPauseAndResumeClick");

    if (this.taskQueue.isEnabled) {
      this.taskQueue.disable();
    } else {
      this.taskQueue.enable();
    }
  }

  public onImportTitlesClick() {
    this._loggingService.debugMethodEnter("card-set-designer", "onImportTitlesClick");

    const titlesToImport = this.importTitles.value;
    const titles: string[] = titlesToImport.split('\n');
    const importTitlesInput: HTMLInputElement = this._importNumbersElementRef.nativeElement;
    titles.forEach((_title: string, index: number) => {
      const trimmedTitle = _title.trim();
      const spacePos = trimmedTitle.indexOf(' ');
      const cardNumber = trimmedTitle.substring(0, spacePos).trim();
      const cardTitle = trimmedTitle.substring(spacePos).trim();

      // Find the card the title should be synched with.
      let card: IdeCard | null = null;
      if (!importTitlesInput.checked) {
        for (let cardIndex = 0; cardIndex < this.cards.length; cardIndex++) {
          const thisCard = this.cards[cardIndex];
          if (thisCard.number.value === cardNumber) {
            card = thisCard;
            break;
          }
        }
      } else {
        card = this.cards[index];
      }

      let someNotImported = false;
      if (card !== null) {
        card.titleIsFrontCaption.setValue(false);
        card.title.setValue(cardTitle);
        if (importTitlesInput.checked) {
          card.number.setValue(cardNumber);
        }
      } else {
        let someNotImported = true;
      }
      if (someNotImported) {
        alert("Some of the titles were not imported!");
      }
    });
  }

  private loadCardSet(getCardSet: GetCardSetDetails) {
    this._loggingService.debugMethodEnter("card-set-designer", "loadCardSet");

    // Add the card-size to the drop down list while things are still being loaded.  The load of the card-sizes may have already happened.
    if (this.cardSizes === null) {
      this.cardSizes = [getCardSet.size];
    }

    // Extract the card-set properties.
    this.cardSizeId.setValue(getCardSet.size === null ? null : getCardSet.size.id); // We may not have the card size object available.  It may be null.
    this.autoNumber.setValue(getCardSet.autoNumber);
    this.autoNumberFormat.setValue(getCardSet.autoNumberFormat);
    this.defaultCardIndex = getCardSet.defaultCardIndex;
    this.edgeColor.setValue(getCardSet.edgeColor);
    this.numbering.setValue(getCardSet.numbering);
    this.numberOfBackFrames = getCardSet.numberOfBackFrames;
    this.numberOfCards.setValue(getCardSet.numberOfCards);
    this.numberOfFrontFrames = getCardSet.numberOfFrontFrames;
    this._releaseId = getCardSet.releaseId; // We only need this for the MoveCardToCardSet dialog box.
    this.sortOrder = getCardSet.sortOrder;
    this.thicknessInPoints.setValue(getCardSet.thicknessInPoints);
    this.title.setValue(getCardSet.title);

    // With the change detection being forced after every card, we want to initialize the card-set now so that the
    // cards look correct once they are initialized.
    // Now that the card-set has been created, update the card-size.
    this.updateCardSize(this.cardSizeId.value);

    // Load all of the cards.
    for (let cardIndex = 0; cardIndex < getCardSet.cards.length; cardIndex++) {
      const card = getCardSet.cards[cardIndex];
      const newCard = this.insertNewCard();
      newCard.back.caption.setValue(card.backFace.caption);
      newCard.back.defaultFrameIndex = card.backFace.defaultFrameIndex;
      newCard.guid = card.guid;

      // Load the back frames.
      for (let imageFrameIndex = 0; imageFrameIndex < getCardSet.numberOfBackFrames; imageFrameIndex++) {
        // Check to see if there is an image.
        if (imageFrameIndex < card.backFace.images.length && card.backFace.images[imageFrameIndex] !== null) {
          // Yes there is. Grab the instance of the GetImage this for-loop is referencing.
          const image = card.backFace.images[imageFrameIndex];
          const bitmapImage = new IdeBitmapImage(image.filename, image.id);
          newCard.back.imageFrames[imageFrameIndex].bitmapImage = bitmapImage;
          this.taskQueue.enqueue(new LoadBitmapTask(this._httpClient, bitmapImage));
        }
      }
      newCard.flippedOrientation = card.flippedOrientation;
      newCard.front.caption.setValue(card.frontFace.caption);
      newCard.front.defaultFrameIndex = card.frontFace.defaultFrameIndex;

      // Load the front frames.
      for (let imageFrameIndex = 0; imageFrameIndex < getCardSet.numberOfFrontFrames; imageFrameIndex++) {
        // Check to see if there is an image.
        if (imageFrameIndex < card.frontFace.images.length && card.frontFace.images[imageFrameIndex] !== null) {
          // Yes there is. Grab the instance of the GetImage this for-loop is referencing.
          const image = card.frontFace.images[imageFrameIndex];
          const bitmapImage = new IdeBitmapImage(image.filename, image.id);
          newCard.front.imageFrames[imageFrameIndex].bitmapImage = bitmapImage;
          this.taskQueue.enqueue(new LoadBitmapTask(this._httpClient, bitmapImage));
        }
      }
      newCard.notes.setValue(card.notes);
      newCard.number.setValue(card.number);
      newCard.title.setValue(card.title);
      newCard.titleIsFrontCaption.setValue(card.titleIsFrontCaption);
    }

    this.refreshAutoNumbering();

    // Extract the orphaned images list.
    this.orphanedImages = getCardSet.orphanedImages.map((_image) => new IdeBitmapImage(_image.filename, _image.id));
    for (let orphanedImageIndex = 0; orphanedImageIndex < this.orphanedImages.length; orphanedImageIndex++) {
      const orphanedImage = this.orphanedImages[orphanedImageIndex];
      this.taskQueue.enqueue(new LoadBitmapTask(this._httpClient, orphanedImage));
    }
  }

  private generatePutCardSetAsJsonForChangeTracking(): string {
    this._loggingService.debugMethodEnter("card-set-designer", "generatePutCardSetAsJsonForChangeTracking");

    const putCardSet = this.generatePutCardSet();
    return JSON.stringify(putCardSet);
  }

  private retrieveCardSetFromRest() {
    this._loggingService.debugMethodEnter("card-set-designer", "retrieveCardSetFromRest");

    // Send a request to retrieve the cardSet from the API.
    this._httpClient.get<GetCardSetDetails>(`/api/card-sets/${this._cardSetGuid}`).toPromise().then((getCardSet: GetCardSetDetails) => {
      this._zone.run(() => this._changeDetectorRef.detach());
      try {
        this.loadCardSet(getCardSet);

        // Now generate the put-card-set so that we can track changes.
        this._lastSavedPutCardSetAsJson = this.generatePutCardSetAsJsonForChangeTracking();
      } finally {
      this._zone.run(() => this._changeDetectorRef.reattach());

        // The task queue is normally disabled upon startup.  Enable it now.
        this.taskQueue.enable();

        this.isLoaded = true; // Allows the card-set-table to render.

        this.readyForSave = true;

        // Everything is started ... close the loading snackbar
        this._snackBarService.dismiss();
      }
    }, () => {
      this._snackBarService.show("Card-set retrieval failed.");
      this._router.navigate([`/card-set/`, this._cardSetGuid]);
    });
  }

  onSaveAndCloseClick() {
    this._loggingService.debugMethodEnter("card-set-designer", "onSaveAndCloseClick");

    this.saveNow().then(() => {
      // Now reroute to the card-set summary screen.
      this._router.navigate([`/card-set/`, this._cardSetGuid]);
    });
  }

  onSaveClick() {
    this._loggingService.debugMethodEnter("card-set-designer", "onSaveClick");

    this.saveNow();
  }

  private generatePutCardSet(): PutCardSet {
    this._loggingService.debugMethodEnter("card-set-designer", "generatePutCardSet");

    const putCards: PutCard[] = [];
    for (let cardIndex = 0; cardIndex < this.cards.length; cardIndex++) {
      const card: IdeCard = this.cards[cardIndex];
      const backFace: PutCardFace = {
        caption: card.back.caption.value === null ? "" : card.back.caption.value,
        defaultFrameIndex: card.back.defaultFrameIndex,
        images: card.back.imageFrames.map<PutImage>((ideImageFrame) => {
          const putImage: PutImage | null = ideImageFrame.bitmapImage !== null ? {
            filename: ideImageFrame.bitmapImage.filename === null ? "" : ideImageFrame.bitmapImage.filename,
            id: ideImageFrame.bitmapImage.imageId
          } : null;
          return putImage;
        })
      };
      const frontFace: PutCardFace = {
        caption: card.front.caption.value === null ? "" : card.front.caption.value,
        defaultFrameIndex: card.front.defaultFrameIndex,
        images: card.front.imageFrames.map<PutImage>((ideImageFrame) => {
          const putImage: PutImage = ideImageFrame.bitmapImage !== null ? {
            filename: ideImageFrame.bitmapImage.filename === null ? "" : ideImageFrame.bitmapImage.filename,
            id: ideImageFrame.bitmapImage.imageId
          } : null;
          return putImage;
        })
      };
      const putCard: PutCard = {
        backFace,
        flippedOrientation: card.flippedOrientation,
        frontFace,
        guid: card.guid,
        notes: card.notes.value === null ? "" : card.notes.value,
        number: card.number.value === null ? "" : card.number.value,
        title: card.title.value === null ? "" : card.title.value,
        titleIsFrontCaption: card.titleIsFrontCaption.value === true
      };
      putCards.push(putCard);
    }

    // Validate and apply a default value for the default card index.
    if (this.cards.length === 0) {
      this.defaultCardIndex = null; // There are no cards.  Default card index must be null.
    } else if (this.defaultCardIndex >= this.cards.length) {
      this.defaultCardIndex = this.cards.length - 1; // There are cards but the default card was deleted.  Fix the default card index.
    } else if (this.defaultCardIndex === null) {
      this.defaultCardIndex = 0; // There are cards but no default card index was specified.  Set it to the first card.
    }

    const putCardSet: PutCardSet = {
      autoNumber: this.autoNumber.value,
      autoNumberFormat: this.autoNumberFormat.value === null ? "" : this.autoNumberFormat.value,
      cards: putCards,
      cardSizeId: this.cardSizeId.value,
      defaultCardIndex: this.defaultCardIndex,
      edgeColor: this.edgeColor.value === null ? "" : this.edgeColor.value,
      numbering: this.numbering.value,
      numberOfBackFrames: this.numberOfBackFrames,
      numberOfCards: Number(this.numberOfCards.value),
      numberOfFrontFrames: this.numberOfFrontFrames,
      sortOrder: this.sortOrder,
      orphanedImages: this.orphanedImages.map((_orphanedImage: IdeBitmapImage) => {
        return {
          filename: _orphanedImage.filename,
          id: _orphanedImage.imageId
        }
      }),
      thicknessInPoints: Number(this.thicknessInPoints.value),
      title: this.title.value
    };

    return putCardSet;
  }

  private saveNow(): Promise<boolean> {
    this._loggingService.debugMethodEnter("card-set-designer", "saveNow");

    return new Promise<boolean>((resolve, reject) => {
      if (this.taskQueue.hasChangeTasksQueued) {
        this._snackBarService.show("Save not supported while updating tasks still running.");
        reject();
      } else if (this.cardSizeId.value === null) {
        this._snackBarService.show("Cannot save until a card size is specified.");
        reject();
      } else if (!this.readyForSave) {
        this._snackBarService.show("Cannot save until card-set is loaded.");
        reject();
      } else {
        this._snackBarService.open("Saving.");
        const putCardSet = this.generatePutCardSet();

        this._httpClient.put<GetCardSetDetails>(`/api/card-sets/${this._cardSetGuid}`, putCardSet).toPromise().then(() => {
          this._snackBarService.show("Card-set saved.");

          // Indicate that there are no changes, now that the card-set is saved.  This will prevent the can-deactivate from stepping in.
          this._lastSavedPutCardSetAsJson = JSON.stringify(putCardSet);

          resolve();
        }, () => {
          this._snackBarService.show("Card-set save rejected.");
          reject();
        }).catch((_errorResponse: HttpErrorResponse) => {
          this._snackBarService.show(`An error occurred saving the card-set.  ${_errorResponse.message} ${_errorResponse.error}`);
          reject();
        });
      }
    });
  }

  public onAutoNumberChange() {
    this._loggingService.debugMethodEnter("card-set-designer", "onAutoNumberChange");

    this.refreshAutoNumbering();
  }

  public onAutoNumberFormatChange() {
    this._loggingService.debugMethodEnter("card-set-designer", "onAutoNumberFormatChange");

    this.refreshAutoNumbering();
  }

  public onCardSizeChange() {
    this._loggingService.debugMethodEnter("card-set-designer", "onCardSizeChange");

    this.updateCardSize(this.cardSizeId.value);
  }

  moveCardToCardSet(card: IdeCard, cardSetId: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "moveCardToCardSet");

    const promises: Promise<void>[] = [];

    // Move the images to the new card-set and generate promises for all of the asychronous operations.
    for (let frontIndex = 0; frontIndex < card.front.imageFrames.length; frontIndex++) {
      const bitmapImage: IdeBitmapImage = card.front.imageFrames[frontIndex].bitmapImage;
      const frontPromise = this._imageService.moveToCardSet(bitmapImage.imageId, cardSetId);
      promises.push(frontPromise);
    }
    for (let backIndex = 0; backIndex < card.back.imageFrames.length; backIndex++) {
      const bitmapImage: IdeBitmapImage = card.back.imageFrames[backIndex].bitmapImage;
      const backPromise = this._imageService.moveToCardSet(bitmapImage.imageId, cardSetId);
      promises.push(backPromise);
    }

    // Wait until all of the promises have completed.
    Promise.all(promises).then(() => {
      // Get the card-set so that we can 'Put' it.  We can't use the generatePutCard because it uses the IDE as a parameter, not a GetCardSetDetails.
      this._httpClient.get<GetCardSetDetails>(`/api/card-sets/${cardSetId}`).toPromise().then((getCardSet: GetCardSetDetails) => {
        const putCardSet: PutCardSet = {
          autoNumber: getCardSet.autoNumber,
          autoNumberFormat: getCardSet.autoNumberFormat,
          cards: getCardSet.cards.map<PutCard>((_getCard: GetCard) => {
            return {
              backFace: {
                caption: _getCard.backFace.caption,
                defaultFrameIndex: _getCard.backFace.defaultFrameIndex,
                images: _getCard.backFace.images.map<PutImage>((_image: GetImage) => {
                  return {
                    filename: _image.filename,
                    id: _image.id
                  }
                })
              },
              flippedOrientation: _getCard.flippedOrientation,
              frontFace: {
                caption: _getCard.frontFace.caption,
                defaultFrameIndex: _getCard.frontFace.defaultFrameIndex,
                images:_getCard.frontFace.images.map<PutImage>((_image: GetImage) => {
                  return {
                    filename: _image.filename,
                    id: _image.id
                  }
                })
              },
              guid: _getCard.guid,
              notes: _getCard.notes,
              number: _getCard.number,
              title: _getCard.title,
              titleIsFrontCaption: _getCard.titleIsFrontCaption
            }
          }).concat({
            backFace: {
              caption: card.back.caption.value,
              defaultFrameIndex: card.back.defaultFrameIndex,
              images: card.back.imageFrames.map<PutImage>((_imageFrame: IdeImageFrame) => {
                return {
                  filename: _imageFrame.bitmapImage.filename,
                  id: _imageFrame.bitmapImage.imageId
                }
              })
            },
            flippedOrientation: card.flippedOrientation,
            frontFace: {
              caption: card.front.caption.value,
              defaultFrameIndex: card.front.defaultFrameIndex,
              images: card.front.imageFrames.map<PutImage>((_imageFrame: IdeImageFrame) => {
                return {
                  filename: _imageFrame.bitmapImage.filename,
                  id: _imageFrame.bitmapImage.imageId
                }
              })
            },
            guid: card.guid,
            notes: card.notes.value,
            number: card.number.value,
            title: card.title.value,
            titleIsFrontCaption: card.titleIsFrontCaption.value === true
          }),
          cardSizeId: this.cardSizeId.value,
          defaultCardIndex: 0,
          edgeColor: getCardSet.edgeColor,
          numbering: getCardSet.numbering,
          numberOfBackFrames: getCardSet.numberOfBackFrames,
          numberOfCards: getCardSet.numberOfCards,
          numberOfFrontFrames: getCardSet.numberOfFrontFrames,
          orphanedImages: getCardSet.orphanedImages.map<PutImage>((_image: GetImage) => {
            return {
              filename: _image.filename,
              id: _image.id
            }
          }),
          sortOrder: getCardSet.sortOrder,
          thicknessInPoints: this.thicknessInPoints.value,
          title: getCardSet.title
        };

        this._httpClient.put<GetCardSetDetails>(`/api/card-sets/${cardSetId}`, putCardSet).toPromise().then(() => {
          // Remove the card from the card-set.
          this.removeCard(this.getCardIndex(card));

          this._snackBarService.show(`Card moved to new card-set.`);
        });
      });
    }, () => {
      this._snackBarService.show(`Error moving one or more images to new card-set.`);
      return;
    });
  }

  public onRemoveCardClick(index: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRemoveCardClick");

    this.removeCard(index);
  }

  private removeCard(index: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "removeCard");

    this.cards.splice(index, 1);
    this.refreshAutoNumbering();
  }

  public setDefaultCard(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "setDefaultCard");

    this.defaultCardIndex = this.findCardIndex(card);
  }

  private findCardIndex(card: IdeCard): number {
    this._loggingService.debugMethodEnter("card-set-designer", "findCardIndex");

    return this.cards.findIndex((_card: IdeCard) => _card === card);
  }

  /**
   * Moves the card up higher in the card-set.
   * @param card - The card to move.  Cannot be null.  Must not be the first card in the card-set.
   */
  public moveCardUp(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "moveCardUp");

    if (this.cardCanMoveUp(card)) {
      const currentIndex = this.findCardIndex(card);
      this.removeCard(currentIndex);
      this.insertCard(card, currentIndex - 1);
    }
  }

  public moveCardDown(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "moveCardDown");

    if (this.cardCanMoveDown(card)) {
      const currentIndex = this.findCardIndex(card);
      this.removeCard(currentIndex);
      this.insertCard(card, currentIndex + 1);
    }
  }

  /**
   * Inserts a new card into the card-set and returns the new card.
   * @param index The position to insert the new card at.  If not specified, the card is added to the end.
   */
  public insertNewCard(index?: number): IdeCard {
    this._loggingService.debugMethodEnter("card-set-designer", "insertNewCard");

    if (index === undefined) {
      index = this.cards.length;
    }

    const card = new IdeCard();
    this.insertCard(card, index);
    return card;
  }

  public insertCard(card: IdeCard, index: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "insertCard");

    this.updateCardFaceImageFrames(card.front, this.numberOfFrontFrames);
    this.updateCardFaceImageFrames(card.back, this.numberOfBackFrames);
    this.cards.splice(index, 0, card);
    this.refreshAutoNumbering();
  }

  onMoveToCardSetClick(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "onMoveToCardSetClick");

    const cardSetSelectorData: CardSetSelectorData = {
      releaseId: this._releaseId,
      excludeCardSetGuid: this._cardSetGuid
    };

    const ref = this._cardSetSelectorDialog.open(CardSetSelectorComponent, {
      width: '600px',
      height: '400px',
      data: cardSetSelectorData
    });

    const dialogSubscription = new Subscription();
    dialogSubscription.add(ref.afterClosed().subscribe((_cardSetId: number | null | undefined) => {
      dialogSubscription.unsubscribe();

      // Check to see if a new card-set was specified.
      if (_cardSetId !== undefined) {
        if (_cardSetId === null) {
          // Move the card to a new card-set.
          const postCardSet: PostCardSet = {
            releaseId: this._releaseId
          };

          this._httpClient.post<number>(`/api/card-sets`, postCardSet).toPromise().then((_newCardSetId: number) => {
            this.moveCardToCardSet(card, _newCardSetId);
          });
        } else {
          // Move the card to an existing card-set.
          this.moveCardToCardSet(card, _cardSetId);
        }
      }
    }));
  }

  onCancelClick() {
    this._loggingService.debugMethodEnter("card-set-designer", "onCancelClick");

    // This is not running in an Angular zone.
    this._zone.run(() => this._router.navigate(['/card-set/', this._cardSetGuid]));
  }

  onCustomCardSizeClick() {
    this._loggingService.debugMethodEnter("card-set-designer", "onCustomCardSizeClick");

    this._newCardSizeDialog.open(EditCardSizeDialogComponent, {
      height: '200px',
      width: '300px'
    });
  }

  private recognizeText(bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "recognizeText");

    this.taskQueue.enqueue(new RecognizeTextTask(this._imageService, bitmapImage));
  }

  private deskew(bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "deskew");

    this.taskQueue.enqueue(new DeskewTask(this._imageService, bitmapImage, this.borderContrastPercentage.value, this.autoTrim.value));
  }

  private restoreImage(bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "restoreImage");

    this.taskQueue.enqueue(new RestoreImageTask(this._imageService, bitmapImage));
  }

  private autoOrient(bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "autoOrient");

    this.taskQueue.enqueue(new AutoOrientTask(this._imageService, bitmapImage));
  }

  private rotateImageLeft(bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateImageLeft");

    this.taskQueue.enqueue(new RotateImageLeftTask(this._imageService, bitmapImage));
  }

  private rotateImageRight(bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateImageRight");

    this.taskQueue.enqueue(new RotateImageRightTask(this._imageService, bitmapImage));
  }

  private rotateImage180(bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateImage180");

    this.taskQueue.enqueue(new RotateImage180Task(this._imageService, bitmapImage));
  }

  /**
   * Updates the card-size for the current card-set.  This should be done when the user changes the card-size drop-down and also
   * when the component initializes.
   * @param cardSizeId
   */
  private updateCardSize(cardSizeId: number | null) {
    this._loggingService.debugMethodEnter("card-set-designer", "updateCardSize");


    // Check to see if there is a currently selected card-size and that the card-sizes has been loaded.
    if (cardSizeId === null || this.cardSizes === null) {
      // They have not yet been selected and/or loaded.  The current sizes are not available yet.
      this.heightInPixels = defaultImageHeight;
    } else {
      // Get the currently selected card-size from the drop-down.
      const cardSize: GetCardSize = this.cardSizes.find((_cardSize) => _cardSize.id === cardSizeId);

      // Update the images sizes for the card-set.  Factor in the pixels per inch.
      this.heightInPixels = this.widthInPixels * (cardSize.heightInInches / cardSize.widthInInches);
    }
    this.cardSetSizeIsSquare = (this.widthInPixels === this.heightInPixels);
    this.defaultOrientationIsPortrait = (this.widthInPixels < this.heightInPixels);
  }

  /**
   * Scans a card-face for a specific image-id that needs to be updated.
   * @param cardFace
   * @param imageId
   */
  private refreshCardFaceById(cardFace: IdeCardFace, imageId: number): IdeImageFrame | null {
    this._loggingService.debugMethodEnter("card-set-designer", "refreshCardFaceById");

    // We want a for-loop that we can break out of.
    for (let imageFrameIndex = 0; imageFrameIndex < cardFace.imageFrames.length; imageFrameIndex++) {
      const imageFrame = cardFace.imageFrames[imageFrameIndex];
      if (imageFrame.bitmapImage.imageId === imageId) {
        this.taskQueue.push(new LoadBitmapTask(this._httpClient, imageFrame.bitmapImage));
        return imageFrame;
      }
    }

    return null;
  }

  /**
   * Refresh a specific image that was updated.  This method is called when the updated event is received from Signal-R.
   * @param imageId
   */
  private refreshImageById(imageId: number): IdeImageFrame | null {
    this._loggingService.debugMethodEnter("card-set-designer", "refreshImageById");

    // We want a for-loop that we can break out of.
    for (let cardIndex = 0; cardIndex < this.cards.length; cardIndex++) {
      const card = this.cards[cardIndex];

      // Check the front image frames.
      const frontImageFrame = this.refreshCardFaceById(card.front, imageId);
      if (frontImageFrame !== null) {
        return frontImageFrame;
      }

      const backImageFrame = this.refreshCardFaceById(card.back, imageId);
      if (backImageFrame !== null) {
        return backImageFrame;
      }
    }

    return null;
  }

  /** Starts the card flipping animation and dialog box with the card specified. */
  public startCardAnimation(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "startCardAnimation");

    const data: CardFlipperDialogData = {
      title: card.title.value,
      edgeColor: this.edgeColor.value,
      thicknessInPoints: this.thicknessInPoints.value,
      frontBitmapDataUrls: card.front.imageFrames.map((_imageFrame: IdeImageFrame) => _imageFrame.bitmapImage.dataUrl),
      backBitmapDataUrl: card.back.imageFrames[0].bitmapImage.dataUrl
    };
    this._cardFlipDialog.open(CardFlipperDialogComponent, {
      height: '630px',
      width: '550px',
      data
    });
  }

  public imageFrameCanShiftLeft(cardFace: IdeCardFace, imageFrame: IdeImageFrame): boolean {
    this._loggingService.debugMethodEnter("card-set-designer", "imageFrameCanShiftLeft");

    return cardFace.imageFrames.indexOf(imageFrame) > 0;
  }

  public imageFrameCanShiftRight(cardFace: IdeCardFace, imageFrame: IdeImageFrame): boolean {
    this._loggingService.debugMethodEnter("card-set-designer", "imageFrameCanShiftRight");

    return cardFace.imageFrames.indexOf(imageFrame) < cardFace.imageFrames.length - 1;
  }

  public onFlipCardOrientationClick(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "onFlipCardOrientationClick");

    card.flippedOrientation = !card.flippedOrientation;
  }

  private refreshAutoNumbering() {
    this._loggingService.debugMethodEnter("card-set-designer", "refreshAutoNumbering");

    if (this.autoNumber.value) {
      const format = this.autoNumberFormat.value;
      for (let cardIndex = 0; cardIndex < this.cards.length; cardIndex++) {
        const card = this.cards[cardIndex];
        const index = cardIndex + 1;
        card.number.setValue(format.replace(/#/g, index.toString()));
      }
    }
  }

  public onTitleIsFrontCaptionClick(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "onTitleIsFrontCaptionClick");

    if (card.titleIsFrontCaption.value === true) {
      card.title.setValue(card.front.caption.value);
    }
  }

  /**
   * Returns an array of all bitmaps images.
   */
  private bitmapImages(): IdeBitmapImage[] {
    this._loggingService.debugMethodEnter("card-set-designer", "bitmapImages");

    const bitmapImages: IdeBitmapImage[] = []
    this.cards.forEach((_card: IdeCard) => {
      _card.front.imageFrames.forEach((_cardFaceImage) => {
        if (_cardFaceImage.bitmapImage !== null) {
          bitmapImages.push(_cardFaceImage.bitmapImage);
        }
      });
      _card.back.imageFrames.forEach((_cardFaceImage) => {
        if (_cardFaceImage.bitmapImage !== null) {
          bitmapImages.push(_cardFaceImage.bitmapImage)
        }
      });
    });
    return bitmapImages;
  }

  public imagePositionFromString(imagePositionAsString: string): IdeImagePosition {
    this._loggingService.debugMethodEnter("card-set-designer", "imagePositionFromString");

    const tokens: string[] = imagePositionAsString.split(',');
    if (tokens.length < 3) {
      throw Error("String image-position is invalid.");
    }

    return new IdeImagePosition(Number(tokens[0]), tokens[1] === "1" ? true : false, Number(tokens[2]));
  }

  /**
   * Returns the image-frame that the image position is referencing.  If the image position represents an image that does not exist, null is returned.
   * @param cardSet
   */
  public getImageFrame(imagePosition: IdeImagePosition): IdeImageFrame | null {
    this._loggingService.debugMethodEnter("card-set-designer", "getImageFrame");

    if (imagePosition.cardIndex < 0 || imagePosition.cardIndex >= this.cards.length) {
      return null;
    } else {
      const currentCard = this.cards[imagePosition.cardIndex];
      const currentCardFace = imagePosition.cardFaceIsFront ? currentCard.front : currentCard.back;
      return currentCardFace.imageFrames[imagePosition.cardFaceImageIndex];
    }
  }

  public resortImagesClicked(sortOrderIndex: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "resortImagesClicked");

    // Determine which type of sort the card-set is configured for.
    this.sortOrder = sortOrderIndex;

    this.resortImagesNow();
  }

  private resortImagesNow() {
    // Obtain an array of all of the current bitmap objects.
    const cardImages: IdeBitmapImage[] = this.bitmapImages();

    // Push all of the orphaned images into the list also.
    cardImages.push(...this.orphanedImages);

    // Compute the number of image frames.
    const imageFrameCount = this.numberOfFrontFrames + this.numberOfBackFrames;
    const imageFramesAvailable = imageFrameCount * this.cards.length;

    // Determine if there are enough cards for the operation.
    if (cardImages.length > imageFramesAvailable) {
      const moreCardsNeeded = Math.ceil(cardImages.length / imageFrameCount);
      if (confirm(`There is an insufficent number of cards to host ${cardImages.length} images.  Click ok to automatically add ${moreCardsNeeded} more cards?`)) {
        for (let i = 0; i < moreCardsNeeded; i++) {
          this.insertNewCard(); // We do not need the return value ... as long as there is another card added.
          this._zone.run(() => this._changeDetectorRef.detectChanges());
        }
      }
    }

    // Sort the array by filename.
    cardImages.sort((a: IdeBitmapImage, b: IdeBitmapImage) => a.filename.localeCompare(b.filename));

    let currentImagePositionCursor: IdeImagePositionCursor;
    switch (this.sortOrder) {
      case 1:
        currentImagePositionCursor = new FirstToLastBackThenFrontImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
      case 2:
        currentImagePositionCursor = new LastToFirstFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
      case 3:
        currentImagePositionCursor = new LastToFirstBackThenFrontImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
      case 4:
        currentImagePositionCursor = new FrontsThenBacksFirstToLastImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
      case 5:
        currentImagePositionCursor = new FrontsThenBacksLastToFirstImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
      case 6:
        currentImagePositionCursor = new BacksThenFrontsFirstToLastImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
      case 7:
        currentImagePositionCursor = new BacksThenFrontsLastToFirstImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
      default:
        currentImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
        break;
    }

    // Redistribute the images.
    cardImages.forEach(_bitmapImage => {
      const currentImageFrameCursor: IdeImageFrame = this.getImageFrame(currentImagePositionCursor.position);
      currentImageFrameCursor.bitmapImage = _bitmapImage;      
      currentImagePositionCursor.next();

      // If the image was in the orphaned images, remove it.
      this.orphanedImages = this.orphanedImages.filter((_filterBitmapImage: IdeBitmapImage) => _filterBitmapImage.imageId !== _bitmapImage.imageId);
    });

    // Null out the remaining image-frames.
    while (true) { // eslint-disable-line
      const imageFrameCursor = this.getImageFrame(currentImagePositionCursor.position);
      if (imageFrameCursor === null) {
        break;
      } else {
        imageFrameCursor.bitmapImage = null;
        currentImagePositionCursor.next();
      }
    }

    currentImagePositionCursor = null;
  }

  private initializeBitmapImage(data: File): IdeBitmapImage {
    this._loggingService.debugMethodEnter("card-set-designer", "initializeBitmapImage");

    const bitmapImage = new IdeBitmapImage(data.name, null);
    bitmapImage.uploadedFile = data;
    bitmapImage.progress = 0;
    return bitmapImage;
  }

  /**
   * Returns an array of sequential numbers starting at 1.  They are used for the ngFor loop control variables.
   */
  public createRange(number: number | null): number[] {
    this._loggingService.debugMethodEnter("card-set-designer", "createRange");

    const items: number[] = [];
    if (number !== null) {
      for (let i = 1; i <= number; i++) {
        items.push(i);
      }
    }
    return items;
  }

  /**
   * DRAG AND DROP ORPHANS FUNCTIONALITY
   */
  public allowDragOver(event: DragEvent) {
    this._loggingService.debugMethodEnter("card-set-designer", "allowDragOver");

    event.preventDefault();
    event.stopPropagation();
  }

  private findNextBlankImageFrame(imagePositionCursor: IdeImagePositionCursor) {
    this._loggingService.debugMethodEnter("card-set-designer", "findNextBlankImageFrame");

    let imageFrame: IdeImageFrame | null;
    while (true) { // eslint-disable-line
      imageFrame = this.getImageFrame(imagePositionCursor.position);

      // Check to see if we have traversed past the current number of cards.
      if (imageFrame === null) {
        // Append a new card to the bottom.
        this.insertNewCard();
        imageFrame = this.getImageFrame(imagePositionCursor.position);
        break;
      } else {
        // If the current bitmap is empty, then stop and use this image position.
        if (imageFrame.bitmapImage === null) {
          break;
        } else {
          // Move to the next image frame.
          imagePositionCursor.next();
        }
      }
    }
  }

  /**
   * Deletes shiftCount number of images from the card-set at a specific imageFrame.
   * @param imageFrame
   * @param shiftCount
   */
  public onDeleteImageFrameClick(card: IdeCard, cardFace: IdeCardFace, imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onDeleteImageFrameClick");

    // We need a pointer to the last image-frame now, before we insert blank image-frames.
    const imageFrameCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, this.getCardIndex(card), cardFace.isFront, this.getImageFrameIndex(cardFace, imageFrame));

    // Shift all of the images from the current image to the last image.
    while (true) { // eslint-disable-line
      const currentImageFrame = this.getImageFrame(imageFrameCursor.position);
      imageFrameCursor.next();
      const rightImageFrame = this.getImageFrame(imageFrameCursor.position);
      if (rightImageFrame === null) {
        currentImageFrame.bitmapImage = null;
      } else {
        currentImageFrame.bitmapImage = rightImageFrame.bitmapImage;
      }
    }

    // Erase the last image frame.  If there is one.  We may have deleted the last card.
    //const lastImageFrame: IdeImageFrame | null = this.getImageFrame(imageFrameCursor.position);
    //if (lastImageFrame !== null) {
    //  lastImageFrame.bitmapImage = null;
    //}
  }

  public onSetImageFrameAsDefaultClick(cardFace: IdeCardFace, imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onSetImageFrameAsDefaultClick");

    cardFace.defaultFrameIndex = cardFace.imageFrames.indexOf(imageFrame);
  }

  /**
   * Inserts shiftCount number of blank images into the card-set at a specific imageFrame.
   * @param imageFrame
   * @param shiftCount
   */
  public onInsertBlankImageFrameClick(card: IdeCard, cardFace: IdeCardFace, imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onInsertBlankImageFrameClick");

    this.insertBlankImageFrames(card, cardFace, imageFrame, 1);
  }

  public onShiftImageFrameLeftClick(cardFace: IdeCardFace, imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onShiftImageFrameLeftClick");

    const index = cardFace.imageFrames.indexOf(imageFrame);
    cardFace.imageFrames.splice(index, 1);
    cardFace.imageFrames.splice(index - 1, 0, imageFrame);
  }

  public onShiftImageFrameRightClick(cardFace: IdeCardFace, imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onShiftImageFrameRightClick");

    const index = cardFace.imageFrames.indexOf(imageFrame);
    cardFace.imageFrames.splice(index, 1);
    cardFace.imageFrames.splice(index + 1, 0, imageFrame);
  }

  public onClearBitmapClick(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onClearBitmapClick");

    imageFrame.bitmapImage = null;
  }

  public onRotateImageFrameRightClick(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRotateImageFrameRightClick");

    this.rotateImageFrameRight(imageFrame);
  }

  public rotateImageFrameRight(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateImageFrameRight");

    if (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.imageId !== null) {
      this.rotateImageRight(imageFrame.bitmapImage);
    }
  }

  public onRotateImageFrameLeftClick(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRotateImageFrameLeftClick");

    this.rotateImageFrameLeft(imageFrame);
  }

  public rotateImageFrameLeft(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateImageFrameLeft");

    if (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.imageId !== null) {
      this.rotateImageLeft(imageFrame.bitmapImage);
    }
  }

  public onRotateImageFrame180Click(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRotateImageFrame180Click");

    this.rotateImageFrame180(imageFrame);
  }

  public rotateImageFrame180(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateImageFrame180");

    if (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.imageId !== null) {
      this.rotateImage180(imageFrame.bitmapImage);
    }
  }

  public onRecognizeTextClick(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRecognizeTextClick");

    if (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.imageId !== null) {
      this.recognizeText(imageFrame.bitmapImage);
    }
  }

  public onDeskewImageFrameClick(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onDeskewImageFrameClick");

    this.deskewImageFrame(imageFrame);
  }

  public deskewImageFrame(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "deskewImageFrame");

    if (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.imageId !== null) {
      this.deskew(imageFrame.bitmapImage);
    }
  }

  public onAutoOrientClick(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onAutoOrientClick");

    if (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.imageId !== null) {
      this.autoOrient(imageFrame.bitmapImage);
    }
  }

  public onUseTextForCaptionClick(cardFace: IdeCardFace, imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onUseTextForCaptionClick");

    cardFace.caption.setValue(imageFrame.bitmapImage.text);
  }

  public onRestoreImageFrameClick(imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRestoreImageFrameClick");

    if (imageFrame.bitmapImage !== null && imageFrame.bitmapImage.imageId !== null) {
      this.restoreImage(imageFrame.bitmapImage);
    }
  }

  public rotateAllFrontImagesRight() {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateAllFrontImagesRight");

    this.cards.forEach((_card) => _card.front.imageFrames.forEach((_imageFrame) => this.rotateImageFrameRight(_imageFrame)));
  }

  public rotateAllFrontImagesLeft() {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateAllFrontImagesLeft");

    this.cards.forEach((_card) => _card.front.imageFrames.forEach((_imageFrame) => this.rotateImageFrameLeft(_imageFrame)));
  }

  public rotateAllFrontImages180() {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateAllFrontImages180");

    this.cards.forEach((_card) => _card.front.imageFrames.forEach((_imageFrame) => this.rotateImageFrame180(_imageFrame)));
  }

  public rotateAllBackImagesRight() {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateAllBackImagesRight");

    this.cards.forEach((_card) => _card.back.imageFrames.forEach((_imageFrame) => this.rotateImageFrameRight(_imageFrame)));
  }

  public rotateAllBackImagesLeft() {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateAllBackImagesLeft");

    this.cards.forEach((_card) => _card.back.imageFrames.forEach((_imageFrame) => this.rotateImageFrameLeft(_imageFrame)));
  }

  public rotateAllBackImages180() {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateAllBackImages180");

    this.cards.forEach((_card) => _card.back.imageFrames.forEach((_imageFrame) => this.rotateImageFrame180(_imageFrame)));
  }

  public deskewAllFrontImages() {
    this._loggingService.debugMethodEnter("card-set-designer", "deskewAllFrontImages");

    this.cards.forEach((_card) => _card.front.imageFrames.forEach((_imageFrame) => this.deskewImageFrame(_imageFrame)));
  }

  public onRotateCardLeftClick(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRotateCardLeftClick");

    this.rotateCardLeft(card);
  }

  public rotateCardLeft(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateCardLeft");

    card.front.imageFrames.forEach((_imageFrame: IdeImageFrame) => this.rotateImageFrameLeft(_imageFrame));
    card.back.imageFrames.forEach((_imageFrame: IdeImageFrame) => this.rotateImageFrameLeft(_imageFrame));
  }

  public onRotateCardRightClick(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "onRotateCardRightClick");

    this.rotateCardRight(card);
  }

  public rotateCardRight(card: IdeCard) {
    this._loggingService.debugMethodEnter("card-set-designer", "rotateCardRight");

    card.front.imageFrames.forEach((_imageFrame: IdeImageFrame) => this.rotateImageFrameRight(_imageFrame));
    card.back.imageFrames.forEach((_imageFrame: IdeImageFrame) => this.rotateImageFrameRight(_imageFrame));
  }

  public deskewAllBackImages() {
    this._loggingService.debugMethodEnter("card-set-designer", "deskewAllBackImages");

    this.cards.forEach((_card) => _card.back.imageFrames.forEach((_imageFrame) => this.deskewImageFrame(_imageFrame)));
  }

  /**
   * Returns the index of this image frame in the card-face imageFrames array
   */
  private getImageFrameIndex(cardFace: IdeCardFace, imageFrame: IdeImageFrame): number {
    this._loggingService.debugMethodEnter("card-set-designer", "getImageFrameIndex");

    return cardFace.imageFrames.indexOf(imageFrame);
  }

  public isImageFrameSetAsDefault(cardFace: IdeCardFace, imageFrame: IdeImageFrame): boolean {
    this._loggingService.debugMethodEnter("card-set-designer", "isImageFrameSetAsDefault");

    return cardFace.imageFrames[cardFace.defaultFrameIndex] === imageFrame;
  }

  private compareImagePositions(leftImagePosition: IdeImagePosition, rightImagePosition: IdeImagePosition): number {
    this._loggingService.debugMethodEnter("card-set-designer", "compareImagePositions");

    if (leftImagePosition.cardIndex < rightImagePosition.cardIndex) {
      return -1;
    } else if (leftImagePosition.cardIndex > rightImagePosition.cardIndex) {
      return 1;
    } else {
      // They are the same card.  All fronts come before any back.
      if (leftImagePosition.cardFaceIsFront && !rightImagePosition.cardFaceIsFront) {
        return -1;
      } else if (!leftImagePosition.cardFaceIsFront && rightImagePosition.cardFaceIsFront) {
        return 1;
      } else {
        // The same card and face.  Check the image index.
        if (leftImagePosition.cardFaceImageIndex < rightImagePosition.cardFaceImageIndex) {
          return -1;
        } else if (leftImagePosition.cardFaceImageIndex > rightImagePosition.cardFaceImageIndex) {
          return 1;
        }
        else {
          return 0;
        }
      }
    }
  }

  private shiftImageFramesDown(leftCard: IdeCard, leftCardFace: IdeCardFace, leftImageFrame: IdeImageFrame, rightImagePosition: IdeImagePosition, shiftCount: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "shiftImageFramesDown");

    // We are reusing the image position functionality from the image-sorting to maintain the current position
    // for image insertion.
    const stopImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, this.getCardIndex(leftCard), leftCardFace.isFront, this.getImageFrameIndex(leftCardFace, leftImageFrame));
    const leftImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, rightImagePosition.cardIndex, rightImagePosition.cardFaceIsFront, rightImagePosition.cardFaceImageIndex);
    const rightImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, rightImagePosition.cardIndex, rightImagePosition.cardFaceIsFront, rightImagePosition.cardFaceImageIndex);

    // Move the left imagePosition backwards the appropriate number of images.  The left image-position will point to the image-frame to
    // copy to the right image-position..
    for (let index = 0; index < shiftCount; index++) {
      leftImagePositionCursor.previous();
    }

    // Now shift all of the images down, up to our current position.
    while (true) { // eslint-disable-line
      const rightImageFrame = this.getImageFrame(rightImagePositionCursor.position);
      const leftImageFrame = this.getImageFrame(leftImagePositionCursor.position);
      rightImageFrame.bitmapImage = leftImageFrame.bitmapImage;

      if (this.compareImagePositions(leftImagePositionCursor.position, stopImagePositionCursor.position) === 0) {
        break;
      } else {
        rightImagePositionCursor.previous();
        leftImagePositionCursor.previous();
      }
    }

    // Now blank out the remaining image-frames at the top.
    for (let index = 0; index < shiftCount; index++) {
      rightImagePositionCursor.previous();
      this.getImageFrame(rightImagePositionCursor.position).bitmapImage = null;
    }
  }

  private shiftImageFramesUp(dragImagePosition: IdeImagePosition, dropCard: IdeCard, dropCardFace: IdeCardFace, dropImageFrame: IdeImageFrame, shiftCount: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "shiftImageFramesUp");

    // We are reusing the image position functionality from the image-sorting to maintain the current position
    // for image insertion.
    const stopImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, this.getCardIndex(dropCard), dropCardFace.isFront, this.getImageFrameIndex(dropCardFace, dropImageFrame));
    const leftImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, dragImagePosition.cardIndex, dragImagePosition.cardFaceIsFront, dragImagePosition.cardFaceImageIndex);
    const rightImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, dragImagePosition.cardIndex, dragImagePosition.cardFaceIsFront, dragImagePosition.cardFaceImageIndex);

    // Move the left imagePosition backwards the appropriate number of images.  The left image-position will point to the image-frame to
    // copy to the right image-position..
    for (let index = 0; index < shiftCount; index++) {
      rightImagePositionCursor.next();
    }

    // Now shift all of the images down, up to our current position.
    while (true) { //eslint-disable-line
      const rightImageFrame = this.getImageFrame(rightImagePositionCursor.position);
      const leftImageFrame = this.getImageFrame(leftImagePositionCursor.position);
      leftImageFrame.bitmapImage = rightImageFrame.bitmapImage;

      if (this.compareImagePositions(rightImagePositionCursor.position, stopImagePositionCursor.position) === 0) {
        break;
      } else {
        rightImagePositionCursor.next();
        leftImagePositionCursor.next();
      }
    }

    // Now blank out the remaining image-frames at the top.
    for (let index = 0; index < shiftCount; index++) {
      leftImagePositionCursor.next();
      this.getImageFrame(leftImagePositionCursor.position).bitmapImage = null;
    }
  }

  private insertBlankImageFrames(card: IdeCard, cardFace: IdeCardFace, imageFrame: IdeImageFrame, shiftCount: number) {
    this._loggingService.debugMethodEnter("card-set-designer", "insertBlankImageFrames");

    // We need a pointer to the last image-frame now, before we insert blank image-frames.
    const lastImageFrameCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, this.cards.length - 1, this.numberOfBackFrames === 0, this.numberOfBackFrames > 0 ? this.numberOfBackFrames - 1 : this.numberOfFrontFrames - 1);

    // Insert the appropriate number of cards at the end of the card-set needed to insert these images.  This operation should not change
    // the ordinal index of the imageFrame specified.
    const quantityOfNewCardsNeeded = Math.ceil(shiftCount / (this.numberOfFrontFrames + this.numberOfBackFrames));
    for (let index = 0; index < quantityOfNewCardsNeeded; index++) {
      this.insertNewCard();
    }

    // Now shift the lastImageFrame down by the number of shiftCount positions.
    for (let index = 0; index < shiftCount; index++) {
      lastImageFrameCursor.next();
    }

    // Now shift all of the images-frames.
    this.shiftImageFramesDown(card, cardFace, imageFrame, lastImageFrameCursor.position, shiftCount);
  }

  private screenDropOfOrphanedImages(dragBitmapImageCommaDelimitedIds: string) {
    this._loggingService.debugMethodEnter("card-set-designer", "screenDropOfOrphanedImages");

    const imageIds = dragBitmapImageCommaDelimitedIds.split(",");

    const imagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);
    imageIds.forEach((_imageId) => {
      const dragBitmapImageId = Number(_imageId);

      // Find the orphaned bitmap image that was dragged.
      const dragBitmapImage = this.orphanedImages.filter((_orphanedImage) => _orphanedImage.imageId === dragBitmapImageId);
      if (dragBitmapImage.length === 1) {
        this.findNextBlankImageFrame(imagePositionCursor);
        const imageFrame = this.getImageFrame(imagePositionCursor.position);

        // Place this bitmap at this image frame.
        imageFrame.bitmapImage = dragBitmapImage[0];
        imageFrame.bitmapImage.isSelected = false;

        // Remove the placed orphaned image.
        this.orphanedImages = this.orphanedImages.filter((_orphanedImage) => _orphanedImage.imageId !== dragBitmapImageId);
      }
    });
  }

  private screenDropOfClientImages(files: FileList) {
    this._loggingService.debugMethodEnter("card-set-designer", "screenDropOfClientImages");

    // Check to ensure there are files to insert.
    if (files === null) {
      return;
    }

    // We are reusing the image position functionality from the image-sorting to maintain the current position
    // for image insertion.
    const imagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames);

    // Loop through all of the dropped images.
    for (let index = 0; index < files.length; index++) {
      this.findNextBlankImageFrame(imagePositionCursor);
      const imageFrame = this.getImageFrame(imagePositionCursor.position);

      // Place this bitmap at this image frame.
      imageFrame.bitmapImage = this.initializeBitmapImage(files[index]);

      // Add the bitmap to the task queue to load the bitmap.
      this.taskQueue.enqueue(new UploadBitmapTask(this._httpClient, imageFrame.bitmapImage, this._cardSetGuid));

      // Move to the next image frame.
      imagePositionCursor.next();
    }
  }

  /**
   * Drops one or more bitmaps into the card-set.  The bitmaps are placed onto empty bitmap images using the first-to-last-front-then-back sequencing.
   * Any remaining bitmaps are placed on to new cards appended to the end.
   * @param imageFrame - The image frame to insert the bitmaps at or null to append to the end.
   */
  public screenDropOfBitmaps(event: DragEvent) {
    this._loggingService.debugMethodEnter("card-set-designer", "screenDropOfBitmaps");

    // Ensure the parents do not receive the drop event.
    event.preventDefault();
    event.stopPropagation();

    if (event.dataTransfer !== null) {
      this._snackBarService.open(`Processing images dropped onto card-set.`);

      try {
        // Pause the task queue for now.
        this.taskQueue.disable();
        this._zone.run(() => this._changeDetectorRef.detach());
        try {
          // Check to see if the drop was from orphaned images or from the client.
          if (event.dataTransfer.types.indexOf("image-id") >= 0) {
            // These are orphaned images.
            this.screenDropOfOrphanedImages(event.dataTransfer.getData("image-id"));
          } else {
            // These are files dropped from the client machine.
            this.screenDropOfClientImages(event.dataTransfer.files);
          }
        } finally {
          this._zone.run(() => this._changeDetectorRef.reattach());

          // Restart the task queue for now.
          this.taskQueue.enable();

          this.resortImagesNow();
        }
      } finally {
        this._snackBarService.dismiss();
      }
    }
  }

  /**
   * Initiates a drag and drop operation from an image-frame.  Only one image is dragged using the image-position clipboard.
   * @param event
   * @param imageFrame
   */
  public dragStart(event: DragEvent, card: IdeCard, cardFace: IdeCardFace, imageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "dragStart");

    const imagePosition = new IdeImagePosition(this.getCardIndex(card), cardFace.isFront, this.getImageFrameIndex(cardFace, imageFrame));
    event.dataTransfer.setData("image-position", imagePosition.toString());
  }

  /**
   * Initiates a drag and drop operation from orphaned images.  All selected orphans are dragged using the image-id clipboard.
   * @param event
   * @param bitmapImage
   */
  public orphanDragStart(event: DragEvent, bitmapImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "orphanDragStart");

    bitmapImage.isSelected = true;
    const selectedOrphanedImages = this.orphanedImages.filter((_orphanedImage) => _orphanedImage.isSelected);
    const commaDelimitedImageIds = selectedOrphanedImages.map((_orphanedImage) => _orphanedImage.imageId.toString()).join(",");
    event.dataTransfer.setData("image-id", commaDelimitedImageIds);
  }

  /**
   * Processes bitmaps that were dropped into an image-frame.
   * @param dropImageFrame - The image frame to insert the bitmaps at or null to append to the end.
   */
  public frameDropOfBitmaps(event: DragEvent, dropCard: IdeCard, dropCardFace: IdeCardFace, dropImageFrame: IdeImageFrame) {
    this._loggingService.debugMethodEnter("card-set-designer", "frameDropOfBitmaps");

    // Ensure the parents do not receive the drop event.
    event.preventDefault();
    event.stopPropagation();

    if (event.dataTransfer !== null) {
      // Check to see what type of drag and drop this is.
      if (event.dataTransfer.types.indexOf("image-position") >= 0) {
        // This is a single image drag and drop from another image-frame.
        const dropImagePosition = new IdeImagePosition(this.getCardIndex(dropCard), dropCardFace.isFront, this.getImageFrameIndex(dropCardFace, dropImageFrame));
        const dragImagePositionAsString = event.dataTransfer.getData("image-position");
        const dragImagePosition = this.imagePositionFromString(dragImagePositionAsString);
        const dragImageFrame = this.getImageFrame(dragImagePosition);

        // Determine if the item being dragged is before or after the drop position.
        if (this.compareImagePositions(dragImagePosition, dropImagePosition) === 1) {
          // The drag item position is below the drop item position.  We need to shift all image-frames down from the drop position to the drag position.
          // We need to stored the drag item-frame because the shift will overwrite it.
          const dragBitmapImage: IdeBitmapImage = dragImageFrame.bitmapImage;

          // Now shift the images down.
          this.shiftImageFramesDown(dropCard, dropCardFace, dropImageFrame, dragImagePosition, 1);

          // Now drop the bitmap.
          dropImageFrame.bitmapImage = dragBitmapImage;
        } else {
          // The drag item position is above the drop item position.  We need to shift all image-frames up from the drag position to the drop position.
          // We need to stored the drag item-frame because the shift will overwrite it.
          const dragBitmapImage: IdeBitmapImage = dragImageFrame.bitmapImage;

          // The drag item position is above the drop item position.  We need to shift all image-frames up from the drop position to the drag position.
          this.shiftImageFramesUp(dragImagePosition, dropCard, dropCardFace, dropImageFrame, 1);

          // Now drop the bitmap.
          dropImageFrame.bitmapImage = dragBitmapImage;
        }
      } else if (event.dataTransfer.types.indexOf("image-id") >= 0) {
        // This is a drag and drop of one or more orphaned images.
        const dragBitmapCommaDelimitedImageIds = event.dataTransfer.getData("image-id");
        const imageIds = dragBitmapCommaDelimitedImageIds.split(",");

        // Is this a single image drag and drop onto an empty image.  This is a special case where we are not performing
        // an insert.
        if (imageIds.length === 1 && dropImageFrame.bitmapImage === null) {
          const dragBitmapImageId = Number(imageIds[0]);
          const dragBitmapImage = this.orphanedImages.filter((_orphanedImage: IdeBitmapImage) => _orphanedImage.imageId === dragBitmapImageId);
          if (dragBitmapImage.length === 1) {
            dropImageFrame.bitmapImage = dragBitmapImage[0];

            // Remove the placed orphaned image.
            this.orphanedImages = this.orphanedImages.filter((_orphanedImage: IdeBitmapImage) => _orphanedImage.imageId !== dragBitmapImage[0].imageId);
          }
        } else {
          // This is not the special case.  We are inserting each image.
          imageIds.forEach((_imageId) => {
            const dragBitmapImageId = Number(_imageId);

            // Find the orphaned bitmap image that was dragged.
            const dragBitmapImage = this.orphanedImages.filter((_orphanedImage: IdeBitmapImage) => _orphanedImage.imageId === dragBitmapImageId);
            if (dragBitmapImage.length === 1) {
              this.insertBlankImageFrames(dropCard, dropCardFace, dropImageFrame, 1);
              dropImageFrame.bitmapImage = dragBitmapImage[0];
              dropImageFrame.bitmapImage.isSelected = false;

              // Remove the placed orphaned image.
              this.orphanedImages = this.orphanedImages.filter((_orphanedImage: IdeBitmapImage) => _orphanedImage.imageId !== dragBitmapImageId);
            }
          });
        }
      } else {
        // This is a drop of one or more images to append into the card-set.
        const files: FileList = event.dataTransfer.files;

        // Check to ensure there are files to insert.
        if (files === null) {
          return;
        }

        // Is this a single image drag and drop onto an empty image.  This is a special case where we are not performing
        // an insert.
        if (files.length === 1 && dropImageFrame.bitmapImage === null) {
          dropImageFrame.bitmapImage = this.initializeBitmapImage(files[0]);

          // Add it to the sync queue.
          this.taskQueue.enqueue(new UploadBitmapTask(this._httpClient, dropImageFrame.bitmapImage, this._cardSetGuid));
        } else {
          // This is not the special case.  We are inserting each image.
          this.insertBlankImageFrames(dropCard, dropCardFace, dropImageFrame, files.length);

          // Now insert the images.
          const currentImagePositionCursor = new FirstToLastFrontThenBackImagePositionCursor(this.cards.length, this.numberOfFrontFrames, this.numberOfBackFrames, this.getCardIndex(dropCard), dropCardFace.isFront, this.getImageFrameIndex(dropCardFace, dropImageFrame));
          for (let index = 0; index < files.length; index++) {
            // Place the image at this current position.
            const currentImageFrame = this.getImageFrame(currentImagePositionCursor.position);
            currentImageFrame.bitmapImage = this.initializeBitmapImage(files[index]);

            // Add it to the sync queue.
            this.taskQueue.enqueue(new UploadBitmapTask(this._httpClient, currentImageFrame.bitmapImage, this._cardSetGuid));

            // Move the current image position to the next position.
            currentImagePositionCursor.next();
          }
        }
      }
    }
  }

  public onOrphanedImageClick(event: PointerEvent, orphanedImage: IdeBitmapImage) {
    event.preventDefault();
    orphanedImage.isSelected = !orphanedImage.isSelected;
    this.allOrphanedImagesSelected = this.orphanedImages.every((_orphanedImage) => _orphanedImage.isSelected);
    this.someOrphanedImagesSelected = this.orphanedImages.some((_orphanedImage) => _orphanedImage.isSelected);
  }

  /**
   * Delete all of the selected orphaned images from the orphaned images list.
   */
  public deleteSelectedOrphanedImages() {
    this._loggingService.debugMethodEnter("card-set-designer", "deleteSelectedOrphanedImages");

    this.orphanedImages = this.orphanedImages.filter((_orphanedImage) => !_orphanedImage.isSelected);
  }

  /**
   * Processes bitmap images that were dropped into the orphaned images list.
   */
  public orphanDropOfBitmaps(event: DragEvent) {
    this._loggingService.debugMethodEnter("card-set-designer", "orphanDropOfBitmaps");

    // Ensure the parents do not receive the drop event.
    event.preventDefault();
    event.stopPropagation();

    if (event.dataTransfer.types.indexOf("image-position") >= 0) {
      const dragImagePositionAsString = event.dataTransfer.getData("image-position");
      const dragImagePosition = this.imagePositionFromString(dragImagePositionAsString);
      const dragImageFrame = this.getImageFrame(dragImagePosition);
      this.orphanedImages.push(dragImageFrame.bitmapImage);
      dragImageFrame.bitmapImage.isSelected = false;
      dragImageFrame.bitmapImage = null;
    }
  }

  /**
   * Selects or deselects an orphaned image.
   * @param event
   * @param orphanedImage
   */
  public orphanedImageClick(event: MouseEvent, orphanedImage: IdeBitmapImage) {
    this._loggingService.debugMethodEnter("card-set-designer", "orphanedImageClick");

    // When the left mouse button is pressed, automatically select the image.  This makes the multi-image drag and drop more
    // understandable when there are other images checked and the user clicks an unchecked image and starts a drag operation.
    // In that case, the unchecked image being dragged is automatically checked and the user can recognize that all selected
    // images are being dragged.
    if (event.button === 0) {
      orphanedImage.isSelected = !orphanedImage.isSelected;
    }
  }

  public selectAllOrphanedImages() {
    this._loggingService.debugMethodEnter("card-set-designer", "selectAllOrphanedImages");

    if (this.allOrphanedImagesSelected) {
      this.orphanedImages.forEach((_orphanedBitmap) => _orphanedBitmap.isSelected = false)
    } else {
      this.orphanedImages.forEach((_orphanedBitmap) => _orphanedBitmap.isSelected = true)
    }
  }
}
