import { DragDropModule } from '@angular/cdk/drag-drop';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialogModule } from '@angular/material/dialog';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { MatSelectModule } from '@angular/material/select';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSliderModule } from '@angular/material/slider';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatSortModule } from '@angular/material/sort';
import { MatTableModule } from '@angular/material/table';
import { MatTabsModule } from '@angular/material/tabs';
import { MatToolbarModule } from '@angular/material/toolbar';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { AboutComponent } from './about/about.component';
import { AccountConfirmationComponent } from './account-confirmation/account-confirmation.component';
import { AdminHeaderComponent } from './admin/admin-header/admin-header.component';
import { SessionsComponent } from './admin/sessions/sessions.component';
import { DashboardComponent } from './admin/dashboard/dashboard.component';
import { EditRoleDialogComponent } from './admin/edit-role-dialog/edit-role-dialog.component';
import { EditSettingDialogComponent } from './admin/edit-setting-dialog/edit-setting-dialog.component';
import { EmailTestComponent } from './admin/email-test/email-test.component';
import { JwtComponent } from './admin/jwt/jwt.component';
import { MonitorsComponent } from './admin/monitors/monitors.component';
import { RightsComponent } from './admin/rights/rights.component';
import { RolesComponent } from './admin/roles/roles.component';
import { SelectRightsDialogComponent } from './admin/select-rights-dialog/select-rights-dialog.component';
import { SelectRolesDialogComponent } from './admin/select-roles-dialog/select-roles-dialog.component';
import { SelectAccountsDialogComponent } from './admin/select-accounts-dialog/select-accounts-dialog.component';
import { SettingsComponent } from './admin/settings/settings.component';
import { AccountsComponent } from './admin/accounts/accounts.component';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { CardFlipperDialogComponent } from './card-flipper-dialog/card-flipper-dialog.component';
import { CardSetDesignerCanDeactivate } from './card-set-designer/card-set-designer-can-deactivate';
import { CardSetDesignerComponent } from './card-set-designer/card-set-designer.component';
import { CardSetSelectorComponent } from './card-set-selector/card-set-selector.component';
import { CardSetComponent } from './card-set/card-set.component';
import { CardSetsComponent } from './card-sets/card-sets.component';
import { CardSizesComponent } from './card-sizes/card-sizes.component';
import { ChangePasswordComponent } from './change-password/change-password.component';
import { ContentEditableModelDirective } from './directives/content-editable-model/content-editable-model.directive';
import { EditCardSizeDialogComponent } from './edit-card-size-dialog/edit-card-size-dialog.component';
import { EditGenreDialogComponent } from './edit-genre-dialog/edit-genre-dialog.component';
import { EditManufacturerDialogComponent } from './edit-manufacturer-dialog/edit-manufacturer-dialog.component';
import { FilterSelectComponent } from './filter-select/filter-select.component';
import { FooterComponent } from './footer/footer.component';
import { ForgotPasswordDialogComponent } from './forgot-password-dialog/forgot-password-dialog.component';
import { GenresComponent } from './genres/genres.component';
import { HeaderComponent } from './header/header.component';
import { HomeComponent } from './home/home.component';
import { AuthenticationInterceptor } from './interceptors/authentication-interceptor';
import { MaintenanceModeInterceptor } from './interceptors/maintenance-mode-interceptor/maintenance-mode-interceptor';
import { SignalRSetHeaderInterceptorService } from './interceptors/signal-r-set-header-interceptor/signal-r-set-header-interceptor.service';
import { UnauthorizedInterceptorService } from './interceptors/unauthorized-interceptor/unauthorized-interceptor.service';
import { LoginComponent } from './login/login.component';
import { LogoutComponent } from './logout/logout.component';
import { ManufacturersComponent } from './manufacturers/manufacturers.component';
import { SafeHtmlPipe } from './pipes/safe-html/safe-html.pipe';
import { ProfileComponent } from './profile/profile.component';
import { RegistrationComponent } from './registration/registration.component';
import { ReleaseComponent } from './release/release.component';
import { ReleasesComponent } from './releases/releases.component';
import { ResetPasswordComponent } from './reset-password/reset-password.component';
import { SidebarCardComponent } from './sidebar-card/sidebar-card.component';
import { SidebarSearchCardComponent } from './sidebar-search-card/sidebar-search-card.component';
import { SidebarTemplateComponent } from './sidebar-template/sidebar-template.component';
import { MaintenanceModeComponent } from './maintenance-mode/maintenance-mode.component';
import { RestApiComponent } from './api/rest-api/rest-api.component';
import { ApiHeaderComponent } from './api/api-header/api-header.component';
import { FlipTestComponent } from './flip-test/flip-test.component';
import { IntegerContentEditableModelDirective } from './directives/integer-content-editable-model/integer-content-editable-model.directive';
import { CurrencyContentEditableModelDirective } from './directives/currency-content-editable-model/currency-content-editable-model.directive';
import { ContactComponent } from './contact/contact.component';
import { NamespacesApiComponent } from './api/namespaces-api/namespaces-api.component';
import { StatusComponent } from './admin/status/status.component';
import { ClientApiComponent } from './api/client-api/client-api.component';
import { SignalRApiComponent } from './api/signal-r-api/signal-r-api.component';
import { AccountOutboxCollectionApiComponent } from './api/account-outbox-collection-api/account-outbox-collection-api.component';
import { AccountApiComponent } from './api/account-api/account-api.component';
import { AccountsCollectionApiComponent } from './api/accounts-collection-api/accounts-collection-api.component';
import { AccountPasswordApiComponent } from './api/account-password-api/account-password-api.component';
import { AccountRolesCollectionApiComponent } from './api/account-roles-collection-api/account-roles-collection-api.component';
import { AccountRightsCollectionApiComponent } from './api/account-rights-collection-api/account-rights-collection-api.component';
import { AccountAuthenticationApiComponent } from './api/account-authentication-api/account-authentication-api.component';
import { AccountVerificationApiComponent } from './api/account-verification-api/account-verification-api.component';
import { CardChecklistsCollectionApiComponent } from './api/card-checklists-collection-api/card-checklists-collection-api.component';
import { CardSetsCollectionApiComponent } from './api/card-sets-collection-api/card-sets-collection-api.component';
import { CardSetApiComponent } from './api/card-set-api/card-set-api.component';
import { CardSetImagesCollectionApiComponent } from './api/card-set-images-collection-api/card-set-images-collection-api.component';
import { CardSetChecklistsCollectionApiComponent } from './api/card-set-checklists-collection-api/card-set-checklists-collection-api.component';
import { CardSizesCollectionApiComponent } from './api/card-sizes-collection-api/card-sizes-collection-api.component';
import { CardSizeApiComponent } from './api/card-size-api/card-size-api.component';
import { SessionsCollectionApiComponent } from './api/sessions-collection-api/sessions-collection-api.component';
import { GenresCollectionApiComponent } from './api/genres-collection-api/genres-collection-api.component';
import { GenreApiComponent } from './api/genre-api/genre-api.component';
import { ImageBitmapApiComponent } from './api/image-bitmap-api/image-bitmap-api.component';
import { ImageDetailsApiComponent } from './api/image-details-api/image-details-api.component';
import { ImageApiComponent } from './api/image-api/image-api.component';
import { ImageTextApiComponent } from './api/image-text-api/image-text-api.component';
import { OrientedImageApiComponent } from './api/oriented-image-api/oriented-image-api.component';
import { RawImageApiComponent } from './api/raw-image-api/raw-image-api.component';
import { RotatedDegreesImageApiComponent } from './api/rotated-degrees-image-api/rotated-degrees-image-api.component';
import { RotatedImageApiComponent } from './api/rotated-image-api/rotated-image-api.component';
import { RotatedCounterClockwiseImageApiComponent } from './api/rotated-counter-clockwise-image-api/rotated-counter-clockwise-image-api.component';
import { RotatedClockwiseImageApiComponent } from './api/rotated-clockwise-image-api/rotated-clockwise-image-api.component';
import { ManufacturersCollectionApiComponent } from './api/manufacturers-collection-api/manufacturers-collection-api.component';
import { ManufacturerApiComponent } from './api/manufacturer-api/manufacturer-api.component';
import { MonitorsCollectionApiComponent } from './api/monitors-collection-api/monitors-collection-api.component';
import { ReleasesCollectionApiComponent } from './api/releases-collection-api/releases-collection-api.component';
import { ReleaseApiComponent } from './api/release-api/release-api.component';
import { ReleaseChecklistsCollectionApiComponent } from './api/release-checklists-collection-api/release-checklists-collection-api.component';
import { RightsCollectionApiComponent } from './api/rights-collection-api/rights-collection-api.component';
import { RolesCollectionApiComponent } from './api/roles-collection-api/roles-collection-api.component';
import { RoleApiComponent } from './api/role-api/role-api.component';
import { SettingsCollectionApiComponent } from './api/settings-collection-api/settings-collection-api.component';
import { SettingApiComponent } from './api/setting-api/setting-api.component';
import { StatusApiComponent } from './api/status-api/status-api.component';
import { NoticesCollectionApiComponent } from './api/notices-collection-api/notices-collection-api.component';
import { ApiTemplateComponent } from './api/api-template/api-template.component';

@NgModule({
  declarations: [
    AboutComponent,
    AccountConfirmationComponent,
    AdminHeaderComponent,
    AppComponent,
    CardFlipperDialogComponent,
    CardSetDesignerComponent,
    CardSetComponent,
    CardSetsComponent,
    CardSetSelectorComponent,
    CardSizesComponent,
    ChangePasswordComponent,
    SessionsComponent,
    ContentEditableModelDirective,
    IntegerContentEditableModelDirective,
    CurrencyContentEditableModelDirective,
    DashboardComponent,
    EditCardSizeDialogComponent,
    EditGenreDialogComponent,
    EditRoleDialogComponent,
    EditSettingDialogComponent,
    EmailTestComponent,
    FilterSelectComponent,
    FooterComponent,
    ForgotPasswordDialogComponent,
    GenresComponent,
    HeaderComponent,
    HomeComponent,
    JwtComponent,
    LoginComponent,
    LogoutComponent,
    ManufacturersComponent,
    EditManufacturerDialogComponent,
    MonitorsComponent,
    ProfileComponent,
    RegistrationComponent,
    ReleaseComponent,
    ReleasesComponent,
    ResetPasswordComponent,
    RightsComponent,
    RolesComponent,
    SafeHtmlPipe,
    SelectRightsDialogComponent,
    SelectRolesDialogComponent,
    SelectAccountsDialogComponent,
    SidebarCardComponent,
    SidebarSearchCardComponent,
    SidebarTemplateComponent,
    AccountsComponent,
    SettingsComponent,
    EditSettingDialogComponent,
    MaintenanceModeComponent,
    RestApiComponent,
    ApiHeaderComponent,
    FlipTestComponent,
    ContactComponent,
    NamespacesApiComponent,
    StatusComponent,
    ClientApiComponent,
    SignalRApiComponent,
    AccountOutboxCollectionApiComponent,
    AccountApiComponent,
    AccountsCollectionApiComponent,
    AccountPasswordApiComponent,
    AccountRolesCollectionApiComponent,
    AccountRightsCollectionApiComponent,
    AccountAuthenticationApiComponent,
    AccountVerificationApiComponent,
    CardChecklistsCollectionApiComponent,
    CardSetsCollectionApiComponent,
    CardSetApiComponent,
    CardSetImagesCollectionApiComponent,
    CardSetChecklistsCollectionApiComponent,
    CardSizesCollectionApiComponent,
    CardSizeApiComponent,
    SessionsCollectionApiComponent,
    GenresCollectionApiComponent,
    GenreApiComponent,
    ImageBitmapApiComponent,
    ImageDetailsApiComponent,
    ImageApiComponent,
    ImageTextApiComponent,
    OrientedImageApiComponent,
    RawImageApiComponent,
    RotatedDegreesImageApiComponent,
    RotatedImageApiComponent,
    RotatedCounterClockwiseImageApiComponent,
    RotatedClockwiseImageApiComponent,
    ManufacturersCollectionApiComponent,
    ManufacturerApiComponent,
    MonitorsCollectionApiComponent,
    ReleasesCollectionApiComponent,
    ReleaseApiComponent,
    ReleaseChecklistsCollectionApiComponent,
    RightsCollectionApiComponent,
    RolesCollectionApiComponent,
    RoleApiComponent,
    SettingsCollectionApiComponent,
    SettingApiComponent,
    StatusApiComponent,
    NoticesCollectionApiComponent,
    ApiTemplateComponent
  ],
  imports: [
    MatButtonModule,
    MatCardModule,
    MatCheckboxModule,
    MatDatepickerModule,
    MatDialogModule,
    MatExpansionModule,
    MatFormFieldModule,
    MatGridListModule,
    MatIconModule,
    MatInputModule,
    MatListModule,
    MatMenuModule,
    MatPaginatorModule,
    MatProgressBarModule,
    MatProgressSpinnerModule,
    MatRadioModule,
    MatSidenavModule,
    MatSliderModule,
    MatSnackBarModule,
    MatTableModule,
    MatTabsModule,
    MatToolbarModule,
    MatSelectModule,
    MatSlideToggleModule,
    MatSortModule,

    AppRoutingModule,
    BrowserAnimationsModule,
    BrowserModule,
    DragDropModule,
    FormsModule,
    ReactiveFormsModule
  ],
  entryComponents: [
    CardFlipperDialogComponent
  ],
  bootstrap: [
    AppComponent
  ],
  providers: [
    { provide: HTTP_INTERCEPTORS, useClass: MaintenanceModeInterceptor, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: SignalRSetHeaderInterceptorService, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: AuthenticationInterceptor, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: UnauthorizedInterceptorService, multi: true },
    CardSetDesignerCanDeactivate,
    { provide: Window, useValue: window },
    {
      provide: 'AuthenticatedGuard', useValue: () => {
        return true;
      }
    }
  ]
})
export class AppModule { }
