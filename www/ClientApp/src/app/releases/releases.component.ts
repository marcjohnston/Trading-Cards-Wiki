import { HttpErrorResponse, HttpClient } from '@angular/common/http';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { SelectItem } from '../filter-select/select-item';
import { ErrorMessages } from '../modules/error-messages/error-messages.module';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { GetReleaseSummary } from './get-release-summary';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { HttpResponseErrorInterceptorService } from '../interceptors/http-response-error-interceptor.service';

@Component({
  selector: 'app-releases',
  templateUrl: './releases.component.html',
  styleUrls: ['./releases.component.scss'],
  providers: [HttpResponseErrorInterceptorService]
})
export class ReleasesComponent implements OnInit, OnDestroy {
  private _releases: GetReleaseSummary[]; // Represents all of the releases retrieved from the server.
  public filteredReleases: GetReleaseSummary[]; // Represents the releases that are visible on the client.
  private _distinctYearItems: SelectItem<number | null>[];
  private _distinctTitleItems: SelectItem<string | null>[];
  private _distinctManufacturerItems: SelectItem<number | null>[];
  public manufacturerFilterItems: SelectItem<number | null>[]; // Represents the select-items that are provided to the filter-select component.
  public yearFilterItems: SelectItem<number | null>[]; // Represents the select-items that are provided to the filter-select component.
  public titleFilterItems: SelectItem<string>[]; // Represents the select-items that are provided to the filter-select component.
  public displayedColumns: string[] = ['year', 'manufacturer', 'title', 'cardSetCount', 'cardCount', 'imageCount'];
  private _initSubscriptions = new Subscription();

  constructor(
    private _snackBarService: SnackBarService,
    private _authenticationService: AuthenticationService,
    private _httpClient: HttpClient,
    private _router: Router
  ) {
  }

  /**
   * Checks a set of select-items to determine if a specific year is selected or not.
   * @param year
   * @param selectItems
   */
  private itemIsSelected<T>(value: T | null, selectItems: SelectItem<T | null>[]): boolean {
    return selectItems === null || selectItems.some((_selectItem: SelectItem<T | null>) => _selectItem.id === value && _selectItem.selected);
  }

  private applyTitlesFilter(releases: GetReleaseSummary[]): GetReleaseSummary[] {
    return releases.filter((_release: GetReleaseSummary) => this.itemIsSelected(_release.title, this._distinctTitleItems));
  }

  private applyYearsFilter(releases: GetReleaseSummary[]): GetReleaseSummary[] {
    return releases.filter((_release: GetReleaseSummary) => this.itemIsSelected(_release.year, this._distinctYearItems));
  }

  private applyManufacturerFilter(releases: GetReleaseSummary[]): GetReleaseSummary[] {
    return releases.filter((_release: GetReleaseSummary) => this.itemIsSelected(_release.manufacturer === null ? null : _release.manufacturer.id, this._distinctManufacturerItems));
  }

  private applyRowFiltering() {
    // Update the rows that are visible, based on selections.
    let intermediateRows = this._releases;
    intermediateRows = this.applyYearsFilter(intermediateRows);
    intermediateRows = this.applyManufacturerFilter(intermediateRows);
    this.filteredReleases = this.applyTitlesFilter(intermediateRows);
  }

  public onYearFilterOpened() {
    let intermediateRows = this.applyTitlesFilter(this._releases);
    intermediateRows = this.applyManufacturerFilter(intermediateRows);
    this.yearFilterItems = this.generateYearSelectItems(intermediateRows, this._distinctYearItems);
  }

  public onYearFilterClosed() {
    this.yearFilterItems.forEach((_filteredItem: SelectItem<number | null>) => {
      this._distinctYearItems.find((_item: SelectItem<number | null>) => _item.id === _filteredItem.id).selected = _filteredItem.selected;
    });
    this.applyRowFiltering();
  }

  public onManufacturerFilterClosed() {
    this.manufacturerFilterItems.forEach((_filteredItem: SelectItem<number | null>) => {
      this._distinctManufacturerItems.find((_item: SelectItem<number | null>) => _item.id === _filteredItem.id).selected = _filteredItem.selected;
    });
    this.applyRowFiltering();
  }

  public onTitleFilterClosed() {
    this.titleFilterItems.forEach((_filteredItem: SelectItem<string | null>) => {
      this._distinctTitleItems.find((_item: SelectItem<string | null>) => _item.id === _filteredItem.id).selected = _filteredItem.selected;
    });
    this.applyRowFiltering();
  }

  public onTitleFilterOpened() {
    let intermediateRows = this.applyYearsFilter(this._releases);
    intermediateRows = this.applyManufacturerFilter(intermediateRows);
    this.titleFilterItems = this.generateTitleSelectItems(intermediateRows, this._distinctTitleItems);
  }

  public onManufacturerFilterOpened() {
    let intermediateRows = this.applyTitlesFilter(this._releases);
    intermediateRows = this.applyYearsFilter(intermediateRows);
    this.manufacturerFilterItems = this.generateManufacturerSelectItems(intermediateRows, this._distinctManufacturerItems);
  }

  private generateDistinctSelectItems<T, U>(items: T[], getSelectItem: (value: T) => SelectItem<U>, descending = false): SelectItem<U>[] {
    const selectItems: SelectItem<U>[] = [];
    items.forEach((_item: T) => {
      // Call the parent method to create the select-item.
      const selectItem = getSelectItem(_item);

      // Check to see if there is already an item with the same id.
      if (!selectItems.find((_selectItem: SelectItem<U>) => _selectItem.id === selectItem.id)) {
        // There are none.  Add the distinct select-item to the list.
        selectItems.push(selectItem);
      }
    });

    // Sort the items, but also make sure that the (blank) entry always comes first.
    if (descending) {
      selectItems.sort((_itemA: SelectItem<U>, _itemB: SelectItem<U>) => _itemA.id === null ? -1 : _itemB.title.localeCompare(_itemA.title));
    } else {
      selectItems.sort((_itemA: SelectItem<U>, _itemB: SelectItem<U>) => _itemA.id === null ? -1 : _itemA.title.localeCompare(_itemB.title));
    }
    return selectItems;
  }

  private generateYearSelectItems(releases: GetReleaseSummary[], selections: SelectItem<number | null>[] | null): SelectItem<number | null>[] {
    return this.generateDistinctSelectItems(releases, (_release: GetReleaseSummary) => {
      if (_release.year === null) {
        return {
          id: null,
          selected: this.itemIsSelected(null, selections),
          title: "(blank)"
        };
      } else {
        return {
          id: _release.year,
          selected: this.itemIsSelected(_release.year, selections),
          title: _release.year.toString()
        };
      }
    }, true);
  }

  private generateTitleSelectItems(releases: GetReleaseSummary[], selections: SelectItem<string | null>[] | null): SelectItem<string | null>[] {
    return this.generateDistinctSelectItems(releases, (_release: GetReleaseSummary) => {
      if (_release.title === null) {
        return {
          id: null,
          selected: this.itemIsSelected(null, selections),
          title: "(blank)"
        };
      } else {
        return {
          id: _release.title,
          selected: this.itemIsSelected(_release.title, selections),
          title: _release.title
        };
      }
    });
  }

  private generateManufacturerSelectItems(releases: GetReleaseSummary[], selections: SelectItem<number | null>[] | null): SelectItem<number | null>[] {
    return this.generateDistinctSelectItems(releases, (_release: GetReleaseSummary) => {
      if (_release.manufacturer === null) {
        return {
          id: null,
          selected: this.itemIsSelected(null, selections),
          title: "(blank)"
        };
      } else {
        return {
          id: _release.manufacturer.id,
          selected: this.itemIsSelected(_release.manufacturer === null ? null : _release.manufacturer.id, selections),
          title: _release.manufacturer.name
        };
      }
    });
  }

  ngOnInit() {
    this._httpClient.get<GetReleaseSummary[]>("/api/releases").toPromise().then((releases: GetReleaseSummary[]) => {
      this._releases = releases;
      this.filteredReleases = this._releases;

      // We need to generate the complete set of distinct values for each filter.
      this._distinctYearItems = this.generateYearSelectItems(this._releases, null);
      this._distinctTitleItems = this.generateTitleSelectItems(this._releases, null);
      this._distinctManufacturerItems = this.generateManufacturerSelectItems(this._releases, null);

      // We have to initialize all of the filters with selected select-items, otherwise, there wouldn't be any rows visible.
      this.yearFilterItems = this._distinctYearItems;
      this.manufacturerFilterItems = this._distinctManufacturerItems;
      this.titleFilterItems = this._distinctTitleItems;
    }, (_error: HttpErrorResponse) => {
      this._snackBarService.show(ErrorMessages.getMessage(_error).join('\n'));
    });
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
  }

  public get canAddNew(): boolean {
    return this._authenticationService.userHasRight("PostRelease");
  }

  onRowClick(releaseId: number) {
    this._router.navigate(['/release/', releaseId]);
  }

  onNewClick() {
    this._router.navigate(['/release']);
  }
}
