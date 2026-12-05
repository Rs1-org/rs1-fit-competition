import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminModeratorGuard } from '../../core/guards/admin-moderator.guard';
import { MatchList } from '../../pages/match-list/match-list';
import { MatchDetail } from '../../pages/match-detail/match-detail';
import { MatchSummaryTab } from '../../pages/match-detail/tabs/match-summary-tab';
import { MatchLineupsTab } from '../../pages/match-detail/tabs/match-lineups-tab';
import { MatchStatisticsTab } from '../../pages/match-detail/tabs/match-statistics-tab';
import { MatchPollsTab } from '../../pages/match-detail/tabs/match-polls-tab';
import { MatchReviewsTab } from '../../pages/match-detail/tabs/match-reviews-tab';
import { MatchHeadToHeadTab } from '../../pages/match-detail/tabs/match-head-to-head-tab';
import { ManageMatch } from '../../pages/manage-match/manage-match';
import { ManageLineup } from '../../pages/manage-lineup/manage-lineup';
import { LiveTable } from '../../pages/live/live';
import { StatisticForm } from '../../components/statistic-form/statistic-form';

export const matchesRoutes: Routes = [
  { path: 'live', component: LiveTable },
  { path: 'matches', component: MatchList },
  {
    path: 'matches/:slug',
    component: MatchDetail,
    children: [
      { path: '', pathMatch: 'full', component: MatchSummaryTab },
      { path: 'lineups', component: MatchLineupsTab },
      { path: 'statistics', component: MatchStatisticsTab },
      { path: 'polls', component: MatchPollsTab },
      { path: 'reviews', component: MatchReviewsTab },
      { path: 'head-to-head', component: MatchHeadToHeadTab },
    ],
  },
  { path: 'manage-matches', canActivate: [AdminModeratorGuard], component: ManageMatch },
  { path: 'manage-matches/:slug', canActivate: [AdminModeratorGuard], component: ManageMatch },
  { path: 'manage-lineup/:publicId', canActivate: [AdminModeratorGuard], component: ManageLineup },
  { path: 'manage-statistics/:matchPublicId', canActivate: [AdminModeratorGuard], component: StatisticForm },
];

@NgModule({
  imports: [RouterModule.forChild(matchesRoutes)],
  exports: [RouterModule],
})
export class MatchesRoutingModule {}
