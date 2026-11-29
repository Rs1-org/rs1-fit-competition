import { NgModule } from '@angular/core';
import { MatchesRoutingModule } from './matches-routing.module';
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

/** Lazy feature area: match list, match page with its tabs, match and lineup management. */
@NgModule({
  imports: [
    MatchesRoutingModule,
    MatchList,
    MatchDetail,
    MatchSummaryTab,
    MatchLineupsTab,
    MatchStatisticsTab,
    MatchPollsTab,
    MatchReviewsTab,
    MatchHeadToHeadTab,
    ManageMatch,
    ManageLineup,
  ],
})
export class MatchesModule {}
