import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';
import { PremiumResult } from '../../pages/premium-result/premium-result';

const routes: Routes = [
  { path: 'premium/result', canActivate: [AuthGuard], component: PremiumResult },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class PremiumRoutingModule {}
