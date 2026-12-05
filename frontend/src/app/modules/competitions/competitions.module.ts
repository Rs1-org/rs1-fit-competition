import { NgModule } from '@angular/core';
import { CompetitionsRoutingModule } from './competitions-routing.module';
import { CompetitionList } from '../../pages/competition-list/competition-list';
import { CompetitionDetail } from '../../pages/competition-detail/competition-detail';
import { SeasonDetail } from '../../pages/season-detail/season-detail';
import { RoundDetail } from '../../pages/round-detail/round-detail';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CompetitionForm } from '../../components/competition-form/competition-form';
import { FilterCard } from '../../shared/components/filter-card/filter-card';
import { Pagination } from '../../shared/components/pagination/pagination';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { EmptyState } from '../../shared/components/empty-state/empty-state';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { Button } from '../../shared/components/button/button';
import { Icon } from '../../shared/components/icon/icon';
import { Crest } from '../../shared/components/crest/crest';
import { SeasonForm } from '../../components/season-form/season-form';
import { AppDatePipe, AppNumberPipe } from '../../shared/pipes/regional-format.pipes';
import { Breadcrumb } from '../../shared/components/breadcrumb/breadcrumb';
import { EntityHeader } from '../../shared/components/entity-header/entity-header';
import { StatTile } from '../../shared/components/stat-tile/stat-tile';
import { LeagueTable } from '../../shared/components/league-table/league-table';
import { RoundForm } from '../../components/round-form/round-form';
import { MatchRow } from '../../shared/components/match-row/match-row';

/** Lazy feature area: competitions, seasons and rounds. */
@NgModule({
  declarations: [
    CompetitionList,
    CompetitionDetail,
    SeasonDetail,
    RoundDetail,
  ],
  imports: [
    CompetitionsRoutingModule,
    AppDatePipe,
    AppNumberPipe,
    Breadcrumb,
    Button,
    CompetitionForm,
    Crest,
    EmptyState,
    EntityHeader,
    ErrorBanner,
    FilterCard,
    Icon,
    LeagueTable,
    MatchRow,
    Pagination,
    ReactiveFormsModule,
    RoundForm,
    RouterLink,
    SeasonForm,
    Skeleton,
    StatTile,
  ],
})
export class CompetitionsModule {}
