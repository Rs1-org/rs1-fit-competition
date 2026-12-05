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
import { LiveTable } from '../../pages/live/live';
import { StatisticForm } from '../../components/statistic-form/statistic-form';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterLink, RouterOutlet } from '@angular/router';
import { NgTemplateOutlet } from '@angular/common';
import { Pagination } from '../../shared/components/pagination/pagination';
import { AppDayLabelPipe, AppTimePipe, AppDateTimePipe, AppNumberPipe, AppDatePipe } from '../../shared/pipes/regional-format.pipes';
import { MatchRow } from '../../shared/components/match-row/match-row';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { FilterCard } from '../../shared/components/filter-card/filter-card';
import { EmptyState } from '../../shared/components/empty-state/empty-state';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { ImportExportBar } from '../../shared/components/import-export-bar/import-export-bar';
import { Button } from '../../shared/components/button/button';
import { Icon } from '../../shared/components/icon/icon';
import { Crest } from '../../shared/components/crest/crest';
import { ScoreDisplay } from '../../shared/components/score-display/score-display';
import { StatusBadge } from '../../shared/components/status-badge/status-badge';
import { Breadcrumb } from '../../shared/components/breadcrumb/breadcrumb';
import { SectionTabs } from '../../shared/components/section-tabs/section-tabs';
import { HasRoleDirective } from '../../shared/directives/has-role.directive';
import { MatchEvents } from '../../pages/match-events/match-events';
import { SectionCard } from '../../shared/components/section-card/section-card';
import { MatchStatisticsPanel } from '../../components/match-statistics-panel/match-statistics-panel';
import { MatchPolls } from '../../components/match-polls/match-polls';
import { MatchReviewPanel } from '../../components/match-review-panel/match-review-panel';
import { Paywall } from '../../shared/components/paywall/paywall';
import { InputBox } from '../../shared/components/input-box/input-box';
import { PersonAutocomplete } from '../../shared/components/person-autocomplete/person-autocomplete';
import { LeagueTable } from '../../shared/components/league-table/league-table';

/** Lazy feature area: match list, live table, match page with its tabs, match, lineup and match statistics management. */
@NgModule({
  declarations: [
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
    LiveTable,
    StatisticForm,
  ],
  imports: [
    MatchesRoutingModule,
    AppDatePipe,
    AppDateTimePipe,
    AppDayLabelPipe,
    AppNumberPipe,
    AppTimePipe,
    Breadcrumb,
    Button,
    Crest,
    EmptyState,
    ErrorBanner,
    FilterCard,
    HasRoleDirective,
    Icon,
    ImportExportBar,
    InputBox,
    LeagueTable,
    MatchEvents,
    MatchPolls,
    MatchReviewPanel,
    MatchRow,
    MatchStatisticsPanel,
    NgTemplateOutlet,
    Pagination,
    Paywall,
    PersonAutocomplete,
    ReactiveFormsModule,
    RouterLink,
    RouterOutlet,
    ScoreDisplay,
    SectionCard,
    SectionTabs,
    Skeleton,
    StatusBadge,
  ],
})
export class MatchesModule {}
