import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';
import { PremiumResult } from '../../pages/premium-result/premium-result';

/** Mounted at /premium by the root router; /premium/result is Stripe's return URL. */
export const premiumRoutes: Routes = [
  { path: 'result', canActivate: [AuthGuard], component: PremiumResult },
];

@NgModule({
  imports: [RouterModule.forChild(premiumRoutes)],
  exports: [RouterModule],
})
export class PremiumRoutingModule {}
