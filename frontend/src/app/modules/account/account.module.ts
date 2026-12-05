import { NgModule } from '@angular/core';
import { AccountRoutingModule } from './account-routing.module';
import { Settings } from '../../pages/settings/settings';
import { ProfileComponent } from '../../features/profile/profile.component';
import { AdminUsers } from '../../pages/admin-users/admin-users';

/** Lazy feature area: the signed-in user's settings and profile, and admin user management. */
@NgModule({
  imports: [AccountRoutingModule, Settings, ProfileComponent, AdminUsers],
})
export class AccountModule {}
