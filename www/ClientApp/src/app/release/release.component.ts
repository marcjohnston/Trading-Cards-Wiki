import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { EditManufacturerDialogData } from '../edit-manufacturer-dialog/edit-manufacturer-dialog-data';
import { EditManufacturerDialogComponent } from '../edit-manufacturer-dialog/edit-manufacturer-dialog.component';
import { GetManufacturerDetails } from '../manufacturers/get-manufacturer-details';
import { PutManufacturer } from '../manufacturers/put-manufacturer';
import { ManufacturersService } from '../monitoring-services/manufacturers/manufacturers.service';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { PostCardSet } from '../services/rest/card-sets/post-card-set';
import { DaysService } from '../services/rest/days/days.service';
import { MonthsService } from '../services/rest/months/months.service';
import { PostRelease } from './post-release';
import { GetReleaseSummary } from '../releases/get-release-summary';
import { YearsService } from '../services/rest/years/years.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { ReleaseFormGroup } from './release-form-group';
import { GetRelease } from './get-release';
import { PutRelease } from './put-release';
import { GetCard } from './get-card';
import { PutChecklist } from './put-checklist';
import { GetCardSet } from './get-card-set';
import { MissingBitmapImageService } from '../services/missing-bitmap-image/missing-bitmap-image.service';
import { GetChecklist } from './get-checklist';
import { CardChecklist } from './card-checklist';
import { CardSetChecklist } from './card-set-checklist';
import { Checklist } from './checklist';
import { GetCardSetChecklist } from './get-card-set-checklist';
import { GetCardChecklist } from './get-card-checklist';

const imagesPixelsPerInch = 90; // This constant determine how wide the card images are on the screen.
const unableToUpdateChecklistError = `Unable to update checklist.`;
const notRegisteredTitle = "You must register an account and login to use the these Checklist features.";
const defaultLotName = "untitled lot";

@Component({
  selector: 'app-release',
  templateUrl: './release.component.html',
  styleUrls: ['./release.component.scss'],
  providers: [
    ManufacturersService
  ]
})
export class ReleaseComponent implements OnInit, OnDestroy {
  public id: number | null; // This is the ID of the release being viewed.  If it is null, then a release is being created.
  public getRelease: GetRelease | null = null; // The release may be null while the release is being loaded.
  public manufacturers: GetManufacturerDetails[] = []; // There are no manufacturers loaded at this time.
  private getCardSetChecklists: GetCardSetChecklist[] | null = null; // This is the payload for the checklists.  We hold on to it until the release payload arrives so that we can process it.

  public checklists: CardSetChecklist[] | null = null; // This is the data model for the checklists tab.  It won't be initialized until after the release has been retrieved and processed so that Angular detects the change.  Actual checklists load in a separate payload.

  public allColumns: string[] = ['image', 'title', 'size', 'numbering', 'numberOfCards', 'imageCount'];
  public mobileColumns: string[] = ['image'];
  public displayedColumns: string[] = [];
  public checkListDisplayedColumns: string[] = ['checkbox', 'number', 'title', "value", "cost"];
  public releaseFormGroup = new ReleaseFormGroup();
  public integratedParallels = false; // Integrated parallels are deprecated and will be removed.
  public canCreateMyChecklist = false;
  public isOwner = false; // The HTML uses this to render edit functionality to the owner.

  // Below are the hover titles that are rendered to the user using the HTML title attribute.
  public defaultLotQuantityTitle = notRegisteredTitle;
  public defaultLotGradeTitle = notRegisteredTitle;
  public defaultLotCostTitle = notRegisteredTitle;
  public defaultLotValueTitle = notRegisteredTitle;
  public lotNameTitle = notRegisteredTitle;
  public quantityTitle = notRegisteredTitle;
  public gradeTitle = notRegisteredTitle;
  public costTitle = notRegisteredTitle;
  public valueTitle = notRegisteredTitle;
  public totalTitle = notRegisteredTitle;
  public cardCheckboxTitle = notRegisteredTitle;
  public cardSetCheckboxTitle = notRegisteredTitle;
  public addLotButtonTitle = notRegisteredTitle;
  public deleteLotButtonTitle = notRegisteredTitle;

  private _initSubscriptions = new Subscription();
  private _checklistRequestSent = false;
  private readonly emptyDefaultLotChecklist: Checklist = {
    askValue: null,
    cost: null,
    grade: "",
    isDefaultLot: true,
    lotName: "", // Lot names are non-null.  A blank lot-name is the default lot.
    notes: "",
    purchaseDate: "",
    quantity: 0,
    totalValue: ""
  };

  constructor(
    public yearsService: YearsService,
    public monthsService: MonthsService,
    public daysService: DaysService,
    private _editManufacturerDialog: MatDialog,
    private _manufacturersService: ManufacturersService,
    private _httpClient: HttpClient,
    private _missingBitmapImageService: MissingBitmapImageService,
    private _snackBarService: SnackBarService,
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _authenticationService: AuthenticationService,
    private _zone: NgZone
  ) {
  }

  ngOnInit() {
    this._initSubscriptions.add(this._activatedRoute.paramMap.subscribe((paramMap) => {
      this.id = paramMap.get("id") === null ? null : parseInt(paramMap.get("id"));
      if (this.id !== null) {
        // We need to disable the form-group to start with so that it doesn't appear to be editable while the releaes loads.
        this.releaseFormGroup.disable();

        // Attempt to get the checklists for this release and user.
        this.attemptGetChecklistsPayload();

        // An ID was provided to view a release.
        this._httpClient.get<GetRelease>(`/api/releases/${this.id}`).toPromise().then((_release: GetRelease) => {
          // Store the payload so that the UI can use it and we can process the checklists payload when it arrives.
          this.getRelease = _release;

          // Now that the release is available, check to see if the user is the owner.
          this.checkOwner();

          this.loadFormGroup(this.getRelease);

          // Build the checklist
          this.buildDataModel();
        }, (errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(errorResponse);
        });
      } else {
        // No ID was provided.  Create a new release.
        this.releaseFormGroup.reset();
        this.releaseFormGroup.enable();
      }
    }));

    // The manufacturers are independant of other payloads.
    this._initSubscriptions.add(this._manufacturersService.allManufacturers.subscribe((_manufacturers: GetManufacturerDetails[]) => {
      this.manufacturers = _manufacturers;
    }));

    // We need user login details.
    this._initSubscriptions.add(this._authenticationService.currentUser.subscribe(() => {
      // Now that the user is authenticated, attempt to get the checklists for this release and user.
      this.attemptGetChecklistsPayload();

      // Now that the user is authenticated, check to see if the user is the owner.
      this.checkOwner();
    }));

    this.displayedColumns = this.isMobile ? this.mobileColumns : this.allColumns;
  }

  private checkOwner() {
    // If the release data has been received and the user is authenticated, we can check to see if the user is the owner.
    if (this.getRelease === null) {
      this.isOwner = true; // This is a new release
    } else if (this.getRelease !== null && this._authenticationService.isAuthenticated) {
      this.isOwner = (this._authenticationService.currentUser.value.username === this.getRelease.ownerUserName);
    }
  }

  // When data becomes available, process the next step.
  private attemptGetChecklistsPayload() {
    // Check to see if the release ID is available and the user is logged in.
    if (this.id !== null && this._authenticationService.isAuthenticated && !this._checklistRequestSent) {
      this._checklistRequestSent = true;
      // Request the checklists for this user and this release.
      this._httpClient.get<GetCardSetChecklist[]>(`/api/releases/${this.id}/checklists`).toPromise().then((_getCardSetChecklists: GetCardSetChecklist[]) => {
        // Save the payload and process it when the release payload has been processed.
        this.getCardSetChecklists = _getCardSetChecklists;

        // Now attempt to process the checklists.
        this.attemptProcessChecklists();
      });
    }
  }

  private attemptProcessChecklists() {
    // In order to process the checklists payload, the checklists data model needs to be processed and the checklists payload needs to have arrived.
    if (this.checklists !== null && this.getCardSetChecklists !== null) {
      // Process each card-set in the checklists payload.  The payload is an empty array at a minimum
      this.getCardSetChecklists.forEach((_getCardSetChecklist: GetCardSetChecklist) => {
        // Find the matching card-set.
        const matchingCardSetChecklist: CardSetChecklist | undefined = this.checklists.find((_cardSetChecklist) => _cardSetChecklist.guid === _getCardSetChecklist.guid);
        if (matchingCardSetChecklist !== undefined) {
          // Check to see if there are any card-set checklists to enumerate.
          if (_getCardSetChecklist.checklists !== null) {
            // Enumerate the card-set checklists.
            _getCardSetChecklist.checklists.forEach((_getChecklist: GetChecklist) => {
              // Check to see if this is the default card-set checklist.
              if (_getChecklist.lotName === '') {
                // This is the default checklist for this card-set, add it.  First, ensure there are no other default checklists.
                if (!this.isLotEmpty(matchingCardSetChecklist.defaultLot)) {
                  this._snackBarService.show('There is an error while retrieving your checklists.  There is more than one default card-set checklist.');
                } else {
                  matchingCardSetChecklist.defaultLot = this.toChecklist(_getChecklist);
                }
              } else {
                // This is an additional checklist for this card-set.
                matchingCardSetChecklist.additionalLots.push(this.toChecklist(_getChecklist));
              }
            });
          }

          // Check to see if there are any card checklists to process.
          if (_getCardSetChecklist.cardChecklists !== null) {
            // Process each card in the card-set checklists payload.
            _getCardSetChecklist.cardChecklists.forEach((_getCardChecklist: GetCardChecklist) => {
              // Find the matching card.
              const matchingCardChecklist: CardChecklist | undefined = matchingCardSetChecklist.cardChecklists.find((_cardChecklist) => _cardChecklist.guid === _getCardChecklist.guid);
              if (matchingCardChecklist !== undefined) {
                // Enumerate the card checklists.
                _getCardChecklist.checklists.forEach((_getChecklist) => {
                  // Check to see if this is the default card-set checklist.
                  if (_getChecklist.lotName === '') {
                    // This is the default checklist for this card-set, add it.  First, ensure there are no other default checklists.
                    if (!this.isLotEmpty(matchingCardChecklist.defaultLot)) {
                      this._snackBarService.show('There is an error while retrieving your checklists.  There is more than one default card checklist.');
                    } else {
                      matchingCardChecklist.defaultLot = this.toChecklist(_getChecklist);
                    }
                  } else {
                    // This is an additional checklist for this card-set.
                    matchingCardChecklist.additionalLots.push(this.toChecklist(_getChecklist));
                  }
                });
              } else {
                this._snackBarService.show('There is an error while retrieving your checklists for this release.  You have a checklist for a card that no longer exists.');
              }
            });
          }
        } else {
          this._snackBarService.show('There is an error while retrieving your checklists for this release.  You have a checklist for a card-set that no longer exists.');
        }
      });

      // Now that the checklists are loaded and processed, allow the user to modify.
      this.canCreateMyChecklist = this._authenticationService.userHasRight("PutChecklist");

      if (this.canCreateMyChecklist) {
        this.cardCheckboxTitle = "Check here to indicate you have this card (ungraded) and add it to your checklist.";
        this.cardSetCheckboxTitle = "Check here to indicate you have this entire card-set (ungraded) and add it to your checklist.";
        this.defaultLotQuantityTitle = "Default lot quantities are limited to 1 and can only be changed using the checkbox.  Use the + button in the right column to add a lot to maintain additional quantities or grades.";
        this.defaultLotGradeTitle = "Click to change the grade for the item in this default lot.";
        this.defaultLotCostTitle = "Click to change the amount paid for the item in this default lot.";
        this.defaultLotValueTitle = "Click to change the perceived value for the item in this default lot.";
        this.totalTitle = "This is the total perceived value for the item(s) in this lot.";
        this.lotNameTitle = "Click to change the name for this lot.";
        this.quantityTitle = "Click to change the quantity of cards in this lot.";
        this.gradeTitle = "Click to change the grade rating for this lot.";
        this.costTitle = "Click to change the amount paid for each card in this lot.";
        this.valueTitle = "Click to change the perceived value for each card in this lot.";
        this.addLotButtonTitle = "Click to add a lot with additional details.";
        this.deleteLotButtonTitle = "Click to delete this lot.";
      }
    }
  }

  public get isMobile(): boolean {
    return window.innerWidth < 768;
  }

  /**
   * Convert the incoming payload into a CardLotChecklist that is bound to the UI input fields.
   * @param getCardLotDetail
   */
  private toChecklist(getCardLotDetail: GetChecklist): Checklist {
    const cardLotChecklist: Checklist = {
      askValue: getCardLotDetail.askValue, //.toCurrency(getCardLotDetail.askValue, ''),
      cost: getCardLotDetail.cost, //.toCurrency(getCardLotDetail.cost, ''),
      grade: getCardLotDetail.grade,
      isDefaultLot: getCardLotDetail.lotName === "",
      lotName: getCardLotDetail.lotName,
      notes: getCardLotDetail.notes,
      purchaseDate: getCardLotDetail.purchaseDate === null ? "" : getCardLotDetail.purchaseDate.toString(),
      quantity: getCardLotDetail.quantity, //.toString(),
      totalValue: this.toTotalValue(getCardLotDetail.quantity, getCardLotDetail.cost, getCardLotDetail.askValue)
    };
    return cardLotChecklist;
  }

  private buildDataModel() {
    // Create an empty array of checklists.  We will push new checklists onto this array and then assign this array to the checklists so that Angular detects the change.
    const cardSetChecklistArray: CardSetChecklist[] = [];

    // Loop through each of the card-sets
    this.getRelease.cardSets.forEach((_cardSet: GetCardSet) => {
      // Check to see if this card-set is a parallel.  If so and the user has chosen integrated parallels then we need to skip this parallel card-set because
      // it was already (or will be) processed by the base/template card-set.  In reverse logic, if we are not doing integrated parallels, then we will need to
      // process all card-sets.  Also, if we are doing integrated parallels and this card-set is not a parallel, then we need to process the card-set.
      if (!this.integratedParallels || _cardSet.parallelOf === null) {
        // We will build the card checklists and push them onto a working array.
        const cardChecklistArray: CardChecklist[] = [];

        // Loop through each of the cards in the card-set
        _cardSet.cards.forEach((_card: GetCard) => {
          // Build the card checklist.
          const cardChecklist: CardChecklist = {
            additionalLots: [],
            defaultLot: { ...this.emptyDefaultLotChecklist },
            guid: _card.guid,
            number: _card.number,
            title: _card.title,
            value: _card.value,
            valueAsOf: _card.valueAsOf
          };

          // Push the card checklist onto the array of cards checklists.
          cardChecklistArray.push(cardChecklist);
        });

        const cardSetChecklist: CardSetChecklist = {
          additionalLots: [],
          defaultLot: { ...this.emptyDefaultLotChecklist },
          guid: _cardSet.guid,
          title: _cardSet.title,
          cardChecklists: cardChecklistArray
        }

        // Push the checklist onto the working array.
        cardSetChecklistArray.push(cardSetChecklist);
      }
    });

    // Now perform the final assignment in a fashion that allow Angular to detect changes.
    this.checklists = cardSetChecklistArray;

    // Now attempt to process the checklists payload.
    this.attemptProcessChecklists();
  }

  public getDefaultImageWidth(cardSet: GetCardSet): number | null {
    if (cardSet.defaultImage === null) {
      return null;
    } else {
      return (cardSet.defaultImage.flippedOrientation ? cardSet.cardSize.heightInInches : cardSet.cardSize.widthInInches) * imagesPixelsPerInch;
    }
  }

  public getDefaultImageHeight(cardSet: GetCardSet): number | null {
    if (cardSet.defaultImage === null) {
      return null;
    } else {
      return (cardSet.defaultImage.flippedOrientation ? cardSet.cardSize.widthInInches : cardSet.cardSize.heightInInches) * imagesPixelsPerInch;
    }
  }

  /**
   * Returns the dataUrl from the missing bitmap image service.  This property is being provided for the component Html.
   */
  public get missingBitmapImage(): string {
    return this._missingBitmapImageService.dataUrl.value
  };

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
  }

  public onCardSetCheckboxClick(cardSetChecklist: CardSetChecklist) {
    event.preventDefault();
    if (this.canCreateMyChecklist) {
      if (cardSetChecklist.defaultLot === null) {
        cardSetChecklist.defaultLot = { ...this.emptyDefaultLotChecklist }; // Cloning the empty card lot
        cardSetChecklist.defaultLot.quantity = 1;
      } else {
        cardSetChecklist.defaultLot.quantity = cardSetChecklist.defaultLot.quantity !== 0 ? 0 : 1;
      }
      this.onCardSetUpdate(cardSetChecklist, cardSetChecklist.defaultLot);
    }
  }

  private toPutChecklist(checklist: Checklist): PutChecklist {
    const putCardLotDetails: PutChecklist = {
      askValue: checklist.askValue, //.cleanInputNumber(cardLotChecklist.askValue),
      cost: checklist.cost, // this.cleanInputNumber(cardLotChecklist.cost),
      grade: checklist.grade,
      lotName: checklist.lotName,
      notes: checklist.notes,
      quantity: checklist.quantity, // this.cleanInputNumber(cardLotChecklist.quantity),
      purchaseDate: new Date(checklist.purchaseDate)
    };
    return putCardLotDetails;
  }

  public onCardSetUpdate(cardSetChecklist: CardSetChecklist, lotChecklist: Checklist) {
    // Update the input with the cleaned values.
    lotChecklist.totalValue = this.toTotalValue(lotChecklist.quantity, lotChecklist.cost, lotChecklist.askValue);

    // Send the update to the server.
    this.pushCardSetLotsToServer(cardSetChecklist);
  }

  public onAddCardSetLot(cardSetChecklist: CardSetChecklist) {
    event.preventDefault();
    if (this.canCreateMyChecklist) {
      const newCardSetLot: Checklist = { ... this.emptyDefaultLotChecklist };
      newCardSetLot.lotName = defaultLotName;
      newCardSetLot.isDefaultLot = false;

      if (cardSetChecklist.additionalLots !== null) {
        cardSetChecklist.additionalLots = [...cardSetChecklist.additionalLots, newCardSetLot];
      } else {
        cardSetChecklist.additionalLots = [newCardSetLot];
      }
      this.pushCardSetLotsToServer(cardSetChecklist);
    }
  }

  public onDeleteCardSetLot(event: PointerEvent, cardSetChecklist: CardSetChecklist, cardSetLot: Checklist) {
    cardSetChecklist.additionalLots = cardSetChecklist.additionalLots.filter((_cardSetLot) => _cardSetLot !== cardSetLot);
    this.pushCardSetLotsToServer(cardSetChecklist);
  }

  /**
   * Triggered when the user changes any of the below fields:
   *   lot title (non-default lot),
   *   quantity (non-default lot),
   *   grade,
   *   cost or
   *   value
   * on any of the following groups:
   *   default lot card,
   *   lot card,
   *   parallel card.
   * @param event
   * @param cardChecklist
   * @param cardLot
   */
  public onLotUpdate(cardChecklist: CardChecklist, cardLot: Checklist) {
    // If the user blanks out the lot name on a lot that is not a default lot, supply a default title.
    if (!cardLot.isDefaultLot && cardLot.lotName === "") {
      cardLot.lotName = defaultLotName;
    }

    cardLot.totalValue = this.toTotalValue(cardLot.quantity, cardLot.cost, cardLot.askValue);

    // Send the update to the server.
    this.pushCardChecklistToServer(cardChecklist);
  }

  /**
   * Convert a user-entered string into a number.
   * @param value
   */
  private toCurrency(value: number | null, nullValue: string): string {
    const result = (value === null ? nullValue : value.toLocaleString('en-US', { style: 'currency', currency: 'USD' }));
    return result;
  }

  private toDeltaPercentage(value: number) {
    const absValue = Math.abs(value); // Negative costs or values are not supported.
    const deltaScaledValue = (absValue - 1) * 100; // We subtract 1 to erase the first 100% of the cost so that we can have a delta.  The *100 converts to percentage.
    const operator = deltaScaledValue === 0 ? '' : deltaScaledValue > 0 ? '+' : '-'; // Determine the operator to display.  A value < 1 is a loss of value.
    const absDeltaScaledValue = Math.abs(deltaScaledValue); // Drop any negative symbol.
    const decimalDigits = absDeltaScaledValue >= 10 ? 0 : 2; // If the percentage is greater than 10% or has a zero fractional, then do not show any decimals.
    return `${operator}${absDeltaScaledValue.toFixed(decimalDigits)}%`;
  }

  private toTotalValue(quantity: number, cost: number | null, askValue: number | null): string {
    if (quantity > 0) {
      const totalCost = cost > 0 ? quantity * cost : null;
      const totalValue = askValue > 0 ? quantity * askValue : null;
      if (totalCost !== null || totalValue !== null) {
        const costAsString: string = this.toCurrency(totalCost, 'na');
        const valueAsString: string = this.toCurrency(totalValue, 'na');
        const deltaAsString: string = (totalCost === null || totalValue === null) ? '' : ` (${this.toDeltaPercentage(totalValue / totalCost)})`;
        return `${costAsString}/${valueAsString}${deltaAsString}`;
      }
    } else {
      return '';
    }
  }

  private isLotEmpty(cardLotChecklist: Checklist): boolean {
    return (cardLotChecklist.askValue === this.emptyDefaultLotChecklist.askValue &&
      cardLotChecklist.cost === this.emptyDefaultLotChecklist.cost &&
      cardLotChecklist.grade === this.emptyDefaultLotChecklist.grade &&
      (cardLotChecklist.lotName === this.emptyDefaultLotChecklist.lotName || cardLotChecklist.lotName === defaultLotName) &&
      cardLotChecklist.notes === this.emptyDefaultLotChecklist.notes &&
      cardLotChecklist.purchaseDate === this.emptyDefaultLotChecklist.purchaseDate &&
      cardLotChecklist.quantity === this.emptyDefaultLotChecklist.quantity);
  }

  private pushCardSetLotsToServer(cardSetChecklist: CardSetChecklist) {
    // Create an array that we will use to send to the server that consists of the default lot and additional lots.
    const putChecklists: PutChecklist[] = [];

    // Add the default lot, if it is not empty.
   if (cardSetChecklist.defaultLot !== null && !this.isLotEmpty(cardSetChecklist.defaultLot)) {
     putChecklists.push(this.toPutChecklist(cardSetChecklist.defaultLot));
    }

    // Add the additional lots.
    if (cardSetChecklist.additionalLots !== null) {
      putChecklists.push(...cardSetChecklist.additionalLots
        .filter((_cardSetLot) => !this.isLotEmpty(_cardSetLot))
        .map((_cardSetLot) => this.toPutChecklist(_cardSetLot)));
    }

    // Send the update to the server.
    this._httpClient.put(`/api/card-sets/${cardSetChecklist.guid}/checklists`, putChecklists).toPromise().then(() => {
    }, () => {
      this._snackBarService.show(unableToUpdateChecklistError);
    });
  }

  private pushCardChecklistToServer(cardChecklist: CardChecklist) {
    // Create an array that we will use to send to the server that consists of the default lot and additional lots.
    const putChecklists: PutChecklist[] = [];

    // Add the default lot, if it is not empty.
    if (cardChecklist.defaultLot !== null && !this.isLotEmpty(cardChecklist.defaultLot)) {
      putChecklists.push(this.toPutChecklist(cardChecklist.defaultLot));
    }

    // Add the additional lots.
    if (cardChecklist.additionalLots !== null) {
      putChecklists.push(...cardChecklist.additionalLots
        .filter((_cardLot) => !this.isLotEmpty(_cardLot))
        .map((_cardLot) => this.toPutChecklist(_cardLot)));
    }

    // Send the update to the server.
    this._httpClient.put(`/api/cards/${cardChecklist.guid}/checklists`, putChecklists).toPromise().then(() => {
    }, () => {
      this._snackBarService.show(unableToUpdateChecklistError);
    });
  }

  public onAddLot(event: PointerEvent, cardChecklist: CardChecklist) {
    event.preventDefault();
    if (this.canCreateMyChecklist) {
      // Create a new lot checklist.
      const newCardLot: Checklist = { ...this.emptyDefaultLotChecklist };
      newCardLot.lotName = defaultLotName; // The lot requires a name, otherwise it will collide with the default lot.
      newCardLot.isDefaultLot = false;

      // Add it to the existing list.
      if (cardChecklist.additionalLots !== null) {
        cardChecklist.additionalLots = [...cardChecklist.additionalLots, newCardLot];
      } else {
        cardChecklist.additionalLots = [newCardLot];
      }
      this.pushCardChecklistToServer(cardChecklist);
    }
  }

  public onDeleteLot(event: PointerEvent, cardChecklist: CardChecklist, cardLot: Checklist) {
    cardChecklist.additionalLots = cardChecklist.additionalLots.filter((_cardLot) => _cardLot !== cardLot);
    this.pushCardChecklistToServer(cardChecklist);
  }

  /**
   * When the user clicks on the checkbox for a card, we automatically assign the empty lot name a quantity of 1 or 0.  Only default lots can be checked/clicked.
   * This event is used by both the integrated parallel and template base card checkboxes.
   * @param event
   * @param card
   */
  public onCardLotCheckboxClick(cardChecklist: CardChecklist) {
    event.preventDefault();
    if (this.canCreateMyChecklist) {
      if (cardChecklist.defaultLot === null) {
        cardChecklist.defaultLot = { ...this.emptyDefaultLotChecklist }; // Cloning the empty card lot
        cardChecklist.defaultLot.quantity = 1;
      } else {
        cardChecklist.defaultLot.quantity = cardChecklist.defaultLot.quantity !== 0 ? 0 : 1;
      }
      this.onLotUpdate(cardChecklist, cardChecklist.defaultLot);
    }
  }

  private loadFormGroup(release: GetRelease) {
    this.releaseFormGroup.comments.setValue(release.comments);
    this.releaseFormGroup.day.setValue(release.day);
    this.releaseFormGroup.manufacturerId.setValue(release.manufacturer !== null ? release.manufacturer.id : null);
    this.releaseFormGroup.title.setValue(release.title);
    this.releaseFormGroup.month.setValue(release.month);
    this.releaseFormGroup.year.setValue(release.year);
  }

  public onNewReleaseClick() {
    this._router.navigateByUrl(`/release`);
  }

  public onSaveClick() {
    if (this.releaseFormGroup.valid) {
      if (this.id === null) {
        // Create a new release.
        const postRelease: PostRelease = {
          comments: this.releaseFormGroup.comments.value !== null ? this.releaseFormGroup.comments.value : "",
          day: this.releaseFormGroup.day.value,
          manufacturerId: this.releaseFormGroup.manufacturerId.value,
          month: this.releaseFormGroup.month.value,
          title: this.releaseFormGroup.title.value,
          year: this.releaseFormGroup.year.value
        }
        this._httpClient.post<GetReleaseSummary>("/api/releases", postRelease).toPromise().then((release: GetReleaseSummary) => {
          this._snackBarService.show(`Release '${release.title}' created.`);

          // If there is a failure retrieving the ID identity, close the window.
          if (release.id === 0) {
            this._snackBarService.show(`Unable to retrieve new release details.`);
            this._router.navigateByUrl(`/releases`);
          } else {
            // Reload the screen with the new release.
            this._router.navigateByUrl(`/release/${release.id}`);
          }
        }).catch(() => {
          this._snackBarService.show(`Save failed.`);
        });
      } else {
        // Update an existing release.
        const putRelease: PutRelease = {
          comments: this.releaseFormGroup.comments.value !== null ? this.releaseFormGroup.comments.value : "",
          day: this.releaseFormGroup.day.value,
          manufacturerId: this.releaseFormGroup.manufacturerId.value,
          month: this.releaseFormGroup.month.value,
          title: this.releaseFormGroup.title.value,
          year: this.releaseFormGroup.year.value
        }
        this._httpClient.put<GetRelease>(`/api/releases/${this.id}`, putRelease).toPromise().then((release: GetRelease) => {
          this._snackBarService.show(`Release saved.`);
          if (this.id !== release.id) {
            this._snackBarService.show(`Wrong ID returned from provider.`);
            this._router.navigateByUrl(`/releases`);
          } else {
            this.getRelease = release;
            this.releaseFormGroup.disable();
          }
        }).catch(() => {
          this._snackBarService.show(`Save failed.`);
        });
      }
    }
  }

  public onAddManufacturerClick() {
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
            this.manufacturers = this.manufacturers.concat(_manufacturer);
          });
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }));
  }

  public onCancelClick() {
    if (this.id === null) {
      this._router.navigateByUrl(`/releases`);
    } else {
      // Restore the form group back to the originally loaded release.
      this.loadFormGroup(this.getRelease);
      this.releaseFormGroup.disable();
    }
  }

  onEditClick() {
    this.releaseFormGroup.enable();
  }

  onRowClick(cardSetId: number) {
    this._router.navigateByUrl(`/card-set/${cardSetId}`);
  }

  onNewClick() {
    // We need to get a card-set ID from the server.
    const postCardSet: PostCardSet = {
      releaseId: this.id
    };

    this._httpClient.post<string>(`/api/card-sets`, postCardSet).toPromise().then((newCardSetGuid: string) => {
      // Now navigate to the new card-set.  This is running outside of an Angular zone.
      this._zone.run(() => this._router.navigate(['/card-set-designer/', newCardSetGuid]));
    }, (errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(errorResponse)
    });
  }

  onDeleteClick() {
    if (this.id !== null) {
      if (confirm(`Confirm delete of release ${this.getRelease.title}?`)) {
        this._httpClient.delete<boolean>(`/api/releases/${this.id}`).toPromise().then(() => {
          this._snackBarService.show("Release deleted.");
          this._router.navigate(["/releases/"]);
        }, (errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(errorResponse);
        });
      }
    }
  }
}
