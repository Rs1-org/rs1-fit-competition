import { NgModule } from '@angular/core';
import { PremiumRoutingModule } from './premium-routing.module';
import { PremiumResult } from '../../pages/premium-result/premium-result';
import { RouterLink } from '@angular/router';
import { AppDatePipe } from '../../shared/pipes/regional-format.pipes';
import { PremiumCard } from '../../shared/components/premium-card/premium-card';

/** Lazy feature area: Stripe premium checkout result. */
@NgModule({
  declarations: [
    PremiumResult,
  ],
  imports: [
    PremiumRoutingModule,
    AppDatePipe,
    PremiumCard,
    RouterLink,
  ],
})
export class PremiumModule {}
