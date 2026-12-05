import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';
import { adminGuard } from '../../core/guards/admin.guard';
import { Settings } from '../../pages/settings/settings';
import { ProfileComponent } from '../../features/profile/profile.component';
import { AdminUsers } from '../../pages/admin-users/admin-users';

export const accountRoutes: Routes = [
  { path: 'settings', canActivate: [AuthGuard], component: Settings },
  { path: 'profile', canActivate: [AuthGuard], component: ProfileComponent },
  { path: 'admin/users', canActivate: [adminGuard], component: AdminUsers },
];

@NgModule({
  imports: [RouterModule.forChild(accountRoutes)],
  exports: [RouterModule],
})
export class AccountRoutingModule {}
