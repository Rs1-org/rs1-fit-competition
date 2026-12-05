import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminModeratorGuard } from '../../core/guards/admin-moderator.guard';
import { FormationMarkForm } from '../../components/formation-mark-form/formation-mark-form';
import { FormationForm } from '../../components/formation-form/formation-form';
import { FormationMarkList } from '../../pages/formation-mark-list/formation-mark-list';
import { FormationList } from '../../pages/formation-list/formation-list';
import { PositionList } from '../../pages/position-list/position-list';
import { SubPositionList } from '../../pages/subposition-list/subposition-list';

export const formationsRoutes: Routes = [
  { path: 'formation-mark-list', component: FormationMarkList },
  { path: 'formation-list', component: FormationList },
  { path: 'position-list', component: PositionList },
  { path: 'subposition-list', component: SubPositionList },
  { path: 'manage-formation-marks', canActivate: [AdminModeratorGuard], component: FormationMarkForm },
  { path: 'manage-formation-marks/:slug', canActivate: [AdminModeratorGuard], component: FormationMarkForm },
  { path: 'manage-formations', canActivate: [AdminModeratorGuard], component: FormationForm },
  { path: 'manage-formations/:slug', canActivate: [AdminModeratorGuard], component: FormationForm },
];

@NgModule({
  imports: [RouterModule.forChild(formationsRoutes)],
  exports: [RouterModule],
})
export class FormationsRoutingModule {}
