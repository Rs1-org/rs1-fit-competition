import { NgModule } from '@angular/core';
import { MatchActivityRoutingModule } from './match-activity-routing.module';
import { MatchEvents } from '../../pages/match-events/match-events';
import { MatchEventForm } from '../../components/match-event-form/match-event-form';
import { ReviewMatches } from '../../pages/match-reviews/review-matches';
import { PollForm } from '../../components/poll-form/poll-form';

/** Lazy feature area: match events, match reviews and match polls. */
@NgModule({
  imports: [MatchActivityRoutingModule, MatchEvents, MatchEventForm, ReviewMatches, PollForm],
})
export class MatchActivityModule {}
