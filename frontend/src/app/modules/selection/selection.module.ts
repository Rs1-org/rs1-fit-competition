import { NgModule } from '@angular/core';
import { SelectionRoutingModule } from './selection-routing.module';
import { SelectionList } from '../../pages/selection-list/selection-list';
import { SelectionDetail } from '../../pages/selection-detail/selection-detail';
import { ManageSelection } from '../../pages/manage-selection/manage-selection';
import { CommonModule } from '@angular/common';
import { GenericListComponent } from '../../generic/generic-list/generic-list.component';
import { ReactiveFormsModule } from '@angular/forms';
import { AppNumberPipe } from '../../shared/pipes/regional-format.pipes';
import { RouterLink } from '@angular/router';
import { FilterCard } from '../../shared/components/filter-card/filter-card';
import { EmptyState } from '../../shared/components/empty-state/empty-state';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { Crest } from '../../shared/components/crest/crest';
import { FormChips } from '../../shared/components/form-chips/form-chips';
import { Breadcrumb } from '../../shared/components/breadcrumb/breadcrumb';
import { StatTile } from '../../shared/components/stat-tile/stat-tile';
import { SectionCard } from '../../shared/components/section-card/section-card';
import { PlayerCard } from '../../shared/components/player-card/player-card';
import { MatchRow } from '../../shared/components/match-row/match-row';
import { InputBox } from '../../shared/components/input-box/input-box';
import { Button } from '../../shared/components/button/button';

/** Lazy feature area: national teams (selections). Standalone page components are imported into this NgModule. */
@NgModule({
  declarations: [
    SelectionList,
    SelectionDetail,
    ManageSelection,
  ],
  imports: [
    SelectionRoutingModule,
    AppNumberPipe,
    Breadcrumb,
    Button,
    CommonModule,
    Crest,
    EmptyState,
    ErrorBanner,
    FilterCard,
    FormChips,
    GenericListComponent,
    InputBox,
    MatchRow,
    PlayerCard,
    ReactiveFormsModule,
    RouterLink,
    SectionCard,
    Skeleton,
    StatTile,
  ],
})
export class SelectionModule {}