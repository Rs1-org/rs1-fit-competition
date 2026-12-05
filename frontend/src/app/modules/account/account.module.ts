import { NgModule } from '@angular/core';
import { AccountRoutingModule } from './account-routing.module';
import { Settings } from '../../pages/settings/settings';
import { ProfileComponent } from '../../features/profile/profile.component';
import { AdminUsers } from '../../pages/admin-users/admin-users';
import { ReactiveFormsModule } from '@angular/forms';
import { SectionCard } from '../../shared/components/section-card/section-card';
import { Button } from '../../shared/components/button/button';
import { InputBox } from '../../shared/components/input-box/input-box';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { AppDatePipe, AppNumberPipe } from '../../shared/pipes/regional-format.pipes';
import { RouterLink } from '@angular/router';
import { StatTile } from '../../shared/components/stat-tile/stat-tile';
import { Pagination } from '../../shared/components/pagination/pagination';

/** Lazy feature area: the signed-in user's settings and profile, and admin user management. */
@NgModule({
  declarations: [
    Settings,
    ProfileComponent,
    AdminUsers,
  ],
  imports: [
    AccountRoutingModule,
    AppDatePipe,
    AppNumberPipe,
    Button,
    ErrorBanner,
    InputBox,
    Pagination,
    ReactiveFormsModule,
    RouterLink,
    SectionCard,
    StatTile,
  ],
})
export class AccountModule {}
