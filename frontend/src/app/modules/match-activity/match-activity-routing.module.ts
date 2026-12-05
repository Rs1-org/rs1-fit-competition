import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminModeratorGuard } from '../../core/guards/admin-moderator.guard';
import { MatchEvents } from '../../pages/match-events/match-events';
import { MatchEventForm } from '../../components/match-event-form/match-event-form';
import { ReviewMatches } from '../../pages/match-reviews/review-matches';
import { PollForm } from '../../components/poll-form/poll-form';

export const matchActivityRoutes: Routes = [
  { path: 'match-events', component: MatchEvents },
  { path: 'manage-events/:id', canActivate: [AdminModeratorGuard], component: MatchEventForm },
  { path: 'match-reviews', component: ReviewMatches },
  { path: 'manage-polls/:matchPublicId', canActivate: [AdminModeratorGuard], component: PollForm },
];

@NgModule({
  imports: [RouterModule.forChild(matchActivityRoutes)],
  exports: [RouterModule],
})
export class MatchActivityRoutingModule {}
