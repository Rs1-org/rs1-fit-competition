import { NgModule } from '@angular/core';
import { PremiumRoutingModule } from './premium-routing.module';
import { PremiumResult } from '../../pages/premium-result/premium-result';

/** Lazy feature area: Stripe premium checkout result. */
@NgModule({
  imports: [PremiumRoutingModule, PremiumResult],
})
export class PremiumModule {}
