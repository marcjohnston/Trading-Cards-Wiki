import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AccountConfirmationComponent } from './account-confirmation/account-confirmation.component';
import { SessionsComponent } from './admin/sessions/sessions.component';
import { DashboardComponent } from './admin/dashboard/dashboard.component';
import { EmailTestComponent } from './admin/email-test/email-test.component';
import { JwtComponent } from './admin/jwt/jwt.component';
import { MonitorsComponent } from './admin/monitors/monitors.component';
import { RightsComponent } from './admin/rights/rights.component';
import { RolesComponent } from './admin/roles/roles.component';
import { SettingsComponent } from './admin/settings/settings.component';
import { AccountsComponent } from './admin/accounts/accounts.component';
import { CardSetDesignerCanDeactivate } from './card-set-designer/card-set-designer-can-deactivate';
import { CardSetDesignerComponent } from './card-set-designer/card-set-designer.component';
import { CardSetComponent } from './card-set/card-set.component';
import { CardSetsComponent } from './card-sets/card-sets.component';
import { CardSizesComponent } from './card-sizes/card-sizes.component';
import { ChangePasswordComponent } from './change-password/change-password.component';
import { GenresComponent } from './genres/genres.component';
import { HomeComponent } from './home/home.component';
import { LoginComponent } from './login/login.component';
import { LogoutComponent } from './logout/logout.component';
import { ManufacturersComponent } from './manufacturers/manufacturers.component';
import { MaintenanceModeComponent } from './maintenance-mode/maintenance-mode.component';
import { ProfileComponent } from './profile/profile.component';
import { RegistrationComponent } from './registration/registration.component';
import { ReleaseComponent } from './release/release.component';
import { ReleasesComponent } from './releases/releases.component';
import { ResetPasswordComponent } from './reset-password/reset-password.component';
import { AuthenticatedCanActivateGuardService } from './services/authenticated-can-activate-guard/authenticated-can-activate-guard.service';
import { RestApiComponent } from './api/rest-api/rest-api.component';
import { FlipTestComponent } from './flip-test/flip-test.component';
import { ContactComponent } from './contact/contact.component';
import { StatusComponent } from './admin/status/status.component';
import { ClientApiComponent } from './api/client-api/client-api.component';
import { SignalRApiComponent } from './api/signal-r-api/signal-r-api.component';
import { AccountsCollectionApiComponent } from './api/accounts-collection-api/accounts-collection-api.component';
import { AccountOutboxCollectionApiComponent } from './api/account-outbox-collection-api/account-outbox-collection-api.component';
import { AccountPasswordApiComponent } from './api/account-password-api/account-password-api.component';
import { AccountRightsCollectionApiComponent } from './api/account-rights-collection-api/account-rights-collection-api.component';
import { AccountRolesCollectionApiComponent } from './api/account-roles-collection-api/account-roles-collection-api.component';
import { AccountAuthenticationApiComponent } from './api/account-authentication-api/account-authentication-api.component';
import { AccountVerificationApiComponent } from './api/account-verification-api/account-verification-api.component';
import { CardSetsCollectionApiComponent } from './api/card-sets-collection-api/card-sets-collection-api.component';
import { CardChecklistsCollectionApiComponent } from './api/card-checklists-collection-api/card-checklists-collection-api.component';
import { CardSetApiComponent } from './api/card-set-api/card-set-api.component';
import { CardSetImagesCollectionApiComponent } from './api/card-set-images-collection-api/card-set-images-collection-api.component';
import { CardSetChecklistsCollectionApiComponent } from './api/card-set-checklists-collection-api/card-set-checklists-collection-api.component';
import { CardSizesCollectionApiComponent } from './api/card-sizes-collection-api/card-sizes-collection-api.component';
import { CardSizeApiComponent } from './api/card-size-api/card-size-api.component';
import { SessionsCollectionApiComponent } from './api/sessions-collection-api/sessions-collection-api.component';
import { GenresCollectionApiComponent } from './api/genres-collection-api/genres-collection-api.component';
import { GenreApiComponent } from './api/genre-api/genre-api.component';
import { NamespacesApiComponent } from './api/namespaces-api/namespaces-api.component';
import { ImageBitmapApiComponent } from './api/image-bitmap-api/image-bitmap-api.component';
import { ImageDetailsApiComponent } from './api/image-details-api/image-details-api.component';
import { ImageApiComponent } from './api/image-api/image-api.component';
import { ImageTextApiComponent } from './api/image-text-api/image-text-api.component';
import { OrientedImageApiComponent } from './api/oriented-image-api/oriented-image-api.component';
import { RotatedClockwiseImageApiComponent } from './api/rotated-clockwise-image-api/rotated-clockwise-image-api.component';
import { RotatedCounterClockwiseImageApiComponent } from './api/rotated-counter-clockwise-image-api/rotated-counter-clockwise-image-api.component';
import { RotatedImageApiComponent } from './api/rotated-image-api/rotated-image-api.component';
import { RawImageApiComponent } from './api/raw-image-api/raw-image-api.component';
import { ManufacturersCollectionApiComponent } from './api/manufacturers-collection-api/manufacturers-collection-api.component';
import { ManufacturerApiComponent } from './api/manufacturer-api/manufacturer-api.component';
import { MonitorsCollectionApiComponent } from './api/monitors-collection-api/monitors-collection-api.component';
import { ReleasesCollectionApiComponent } from './api/releases-collection-api/releases-collection-api.component';
import { ReleaseApiComponent } from './api/release-api/release-api.component';
import { RightsCollectionApiComponent } from './api/rights-collection-api/rights-collection-api.component';
import { ReleaseChecklistsCollectionApiComponent } from './api/release-checklists-collection-api/release-checklists-collection-api.component';
import { RolesCollectionApiComponent } from './api/roles-collection-api/roles-collection-api.component';
import { RoleApiComponent } from './api/role-api/role-api.component';
import { SettingsCollectionApiComponent } from './api/settings-collection-api/settings-collection-api.component';
import { SettingApiComponent } from './api/setting-api/setting-api.component';
import { StatusApiComponent } from './api/status-api/status-api.component';
import { NoticesCollectionApiComponent } from './api/notices-collection-api/notices-collection-api.component';
import { AccountApiComponent } from './api/account-api/account-api.component';

@NgModule({
  imports: [
    HttpClientModule,
    RouterModule.forRoot([
      // Anonymous Routes
      { path: '', component: HomeComponent, pathMatch: 'full' },
      { path: 'login', component: LoginComponent },
      { path: 'register', component: RegistrationComponent },
      { path: 'account-confirmation', component: AccountConfirmationComponent },
      { path: 'change-password', component: ChangePasswordComponent },
      { path: 'reset-password', component: ResetPasswordComponent },
      { path: 'logout', component: LogoutComponent },
      { path: 'releases', component: ReleasesComponent},
      { path: 'genres', component: GenresComponent },
      { path: 'manufacturers', component: ManufacturersComponent },
      { path: 'maintenance-mode', component: MaintenanceModeComponent },
      { path: 'card-sizes', component: CardSizesComponent },
      { path: 'card-sets', component: CardSetsComponent },
      { path: 'card-set/:guid', component: CardSetComponent },
      { path: 'release/:id', component: ReleaseComponent },
      { path: 'release', component: ReleaseComponent },

      { path: 'api', component: RestApiComponent },
      { path: 'api/client', component: ClientApiComponent },
      { path: 'api/signal-r', component: SignalRApiComponent },
      { path: 'api/namespaces', component: NamespacesApiComponent },

      { path: 'api/accounts-collection', component: AccountsCollectionApiComponent },
      { path: 'api/account-outbox-collection', component: AccountOutboxCollectionApiComponent },
      { path: 'api/account-password', component: AccountPasswordApiComponent },
      { path: 'api/account-roles-collection', component: AccountRolesCollectionApiComponent },
      { path: 'api/account', component: AccountApiComponent },
      { path: 'api/account-rights-collection', component: AccountRightsCollectionApiComponent },
      { path: 'api/account-authentication', component: AccountAuthenticationApiComponent },
      { path: 'api/account-verification', component: AccountVerificationApiComponent },
      { path: 'api/card-checklists-collection', component: CardChecklistsCollectionApiComponent },
      { path: 'api/card-sets-collection', component: CardSetsCollectionApiComponent },
      { path: 'api/card-set', component: CardSetApiComponent },
      { path: 'api/card-set-images-collection', component: CardSetImagesCollectionApiComponent },
      { path: 'api/card-set-checklists-collection', component: CardSetChecklistsCollectionApiComponent },
      { path: 'api/card-sizes-collection', component: CardSizesCollectionApiComponent },
      { path: 'api/card-size', component: CardSizeApiComponent },
      { path: 'api/sessions-collection', component: SessionsCollectionApiComponent },
      { path: 'api/genres-collection', component: GenresCollectionApiComponent },
      { path: 'api/genre', component: GenreApiComponent },
      { path: 'api/image-bitmap', component: ImageBitmapApiComponent },
      { path: 'api/image-details', component: ImageDetailsApiComponent },
      { path: 'api/image', component: ImageApiComponent },
      { path: 'api/image-text', component: ImageTextApiComponent },
      { path: 'api/oriented-image', component: OrientedImageApiComponent },
      { path: 'api/rotated-clockwise-image', component: RotatedClockwiseImageApiComponent },
      { path: 'api/rotated-counter-clockwise-image', component: RotatedCounterClockwiseImageApiComponent },
      { path: 'api/rotated-180-degrees-image', component: RotatedImageApiComponent },
      { path: 'api/raw-image', component: RawImageApiComponent },
      { path: 'api/manufacturers-collection', component: ManufacturersCollectionApiComponent },
      { path: 'api/manufacturer', component: ManufacturerApiComponent },
      { path: 'api/monitors-collection', component: MonitorsCollectionApiComponent },
      { path: 'api/releases-collection', component: ReleasesCollectionApiComponent },
      { path: 'api/release', component: ReleaseApiComponent },
      { path: 'api/release-checklists-collection', component: ReleaseChecklistsCollectionApiComponent },
      { path: 'api/rights-collection', component: RightsCollectionApiComponent },
      { path: 'api/roles-collection', component: RolesCollectionApiComponent },
      { path: 'api/role', component: RoleApiComponent },
      { path: 'api/settings-collection', component: SettingsCollectionApiComponent },
      { path: 'api/setting', component: SettingApiComponent },
      { path: 'api/status', component: StatusApiComponent },
      { path: 'api/notices-collection', component: NoticesCollectionApiComponent },

      { path: 'flip-test', component: FlipTestComponent },
      { path: 'contact', component: ContactComponent },

      { path: 'profile', component: ProfileComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'card-set-designer/:id', component: CardSetDesignerComponent, canActivate: [AuthenticatedCanActivateGuardService], canDeactivate: [CardSetDesignerCanDeactivate]},

      // These are all administration routes.
      { path: 'sessions', component: SessionsComponent, canActivate: [AuthenticatedCanActivateGuardService], data: { rights: ['GetSessions'] } },
      { path: 'dashboard', component: DashboardComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'email-test', component: EmailTestComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'accounts', component: AccountsComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'roles', component: RolesComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'rights', component: RightsComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'settings', component: SettingsComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'jwt', component: JwtComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'monitors', component: MonitorsComponent, canActivate: [AuthenticatedCanActivateGuardService] },
      { path: 'status', component: StatusComponent, canActivate: [AuthenticatedCanActivateGuardService] }
    ], {
      anchorScrolling: 'enabled'
    })
  ],
  exports: [
    RouterModule
  ]
})
export class AppRoutingModule {
}
