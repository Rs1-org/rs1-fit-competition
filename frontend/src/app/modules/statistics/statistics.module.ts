import { NgModule } from '@angular/core';
import { StatisticsRoutingModule } from './statistics-routing.module';
import { Statistics } from '../../pages/statistics/statistics';
import { StatisticsCharts } from '../../pages/statistics/statistics-charts';
import { AdvancedStatistics } from '../../pages/advanced-statistics/advanced-statistics';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { EventMatchPicker } from '../../components/event-match-picker/event-match-picker';
import { Pagination } from '../../shared/components/pagination/pagination';
import { AppDateTimePipe, AppDatePipe } from '../../shared/pipes/regional-format.pipes';
import { EmptyState } from '../../shared/components/empty-state/empty-state';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { FilterCard } from '../../shared/components/filter-card/filter-card';
import { SectionTabs } from '../../shared/components/section-tabs/section-tabs';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { Button } from '../../shared/components/button/button';
import { Chart } from '../../shared/components/chart/chart';
import { Paywall } from '../../shared/components/paywall/paywall';

/** Lazy feature area: statistics tables, charts and premium advanced statistics. */
@NgModule({
  declarations: [
    Statistics,
    StatisticsCharts,
    AdvancedStatistics,
  ],
  imports: [
    StatisticsRoutingModule,
    AppDatePipe,
    AppDateTimePipe,
    Button,
    Chart,
    EmptyState,
    ErrorBanner,
    EventMatchPicker,
    FilterCard,
    Pagination,
    Paywall,
    ReactiveFormsModule,
    RouterLink,
    SectionTabs,
    Skeleton,
  ],
})
export class StatisticsModule {}
