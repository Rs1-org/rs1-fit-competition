import { NgModule } from '@angular/core';
import { MatchActivityRoutingModule } from './match-activity-routing.module';
import { MatchEvents } from '../../pages/match-events/match-events';
import { MatchEventForm } from '../../components/match-event-form/match-event-form';
import { ReviewMatches } from '../../pages/match-reviews/review-matches';
import { PollForm } from '../../components/poll-form/poll-form';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { EventMatchPicker } from '../../components/event-match-picker/event-match-picker';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { Pagination } from '../../shared/components/pagination/pagination';
import { AppDateTimePipe } from '../../shared/pipes/regional-format.pipes';

/** Lazy feature area: match events, match reviews and match polls. */
@NgModule({
  declarations: [
    MatchEventForm,
    ReviewMatches,
    PollForm,
  ],
  imports: [
    MatchActivityRoutingModule,
    AppDateTimePipe,
    ErrorBanner,
    EventMatchPicker,
    MatchEvents,
    Pagination,
    ReactiveFormsModule,
    RouterLink,
  ],
})
export class MatchActivityModule {}
