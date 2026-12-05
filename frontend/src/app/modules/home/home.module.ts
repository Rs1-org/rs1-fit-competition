import { NgModule } from '@angular/core';
import { HomeRoutingModule } from './home-routing.module';
import { Home } from '../../pages/home/home';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AppDatePipe, AppDateTimePipe, AppNumberPipe } from '../../shared/pipes/regional-format.pipes';
import { LiveCard } from '../../shared/components/live-card/live-card';
import { MatchRow } from '../../shared/components/match-row/match-row';
import { StatTile } from '../../shared/components/stat-tile/stat-tile';
import { SectionCard } from '../../shared/components/section-card/section-card';
import { Chart } from '../../shared/components/chart/chart';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { EmptyState } from '../../shared/components/empty-state/empty-state';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';

/** Lazy feature area: the home page. */
@NgModule({
  declarations: [
    Home,
  ],
  imports: [
    HomeRoutingModule,
    AppDatePipe,
    AppDateTimePipe,
    AppNumberPipe,
    Chart,
    EmptyState,
    ErrorBanner,
    LiveCard,
    MatchRow,
    RouterLink,
    RouterLinkActive,
    SectionCard,
    Skeleton,
    StatTile,
  ],
})
export class HomeModule {}
