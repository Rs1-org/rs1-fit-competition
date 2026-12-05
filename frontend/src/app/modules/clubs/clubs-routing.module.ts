import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminModeratorGuard } from '../../core/guards/admin-moderator.guard';
import { ClubList } from '../../pages/club-list/club-list';
import { ClubDetail } from '../../pages/club-detail/club-detail';
import { ClubForm } from '../../components/club-form/club-form';

export const clubsRoutes: Routes = [
  { path: 'clubs', component: ClubList },
  { path: 'clubs/:slug', component: ClubDetail },
  { path: 'manage-clubs', canActivate: [AdminModeratorGuard], component: ClubForm },
  { path: 'manage-clubs/:slug', canActivate: [AdminModeratorGuard], component: ClubForm },
];

@NgModule({
  imports: [RouterModule.forChild(clubsRoutes)],
  exports: [RouterModule],
})
export class ClubsRoutingModule {}
