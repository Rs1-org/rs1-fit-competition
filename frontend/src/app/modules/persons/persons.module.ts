import { NgModule } from '@angular/core';
import { PersonsRoutingModule } from './persons-routing.module';
import { PlayerList } from '../../pages/player-list/player-list';
import { PlayerView } from '../../pages/player-view/player-view';
import { RefereeList } from '../../pages/referee-list/referee-list';
import { RefereeView } from '../../pages/referee-view/referee-view';
import { ManagerList } from '../../pages/manager-list/manager-list';
import { ManagerView } from '../../pages/manager-view/manager-view';
import { ManagePlayers } from '../../pages/manage-players/manage-players';
import { ManageReferees } from '../../pages/manage-referees/manage-referees';
import { ManageManagers } from '../../pages/manage-managers/manage-managers';
import { GenericListComponent } from '../../generic/generic-list/generic-list.component';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { AppDatePipe, AppCurrencyPipe, AppNumberPipe } from '../../shared/pipes/regional-format.pipes';
import { PersonAutocomplete } from '../../shared/components/person-autocomplete/person-autocomplete';
import { HasRoleDirective } from '../../shared/directives/has-role.directive';
import { RouterModule } from '@angular/router';
import { Breadcrumb } from '../../shared/components/breadcrumb/breadcrumb';
import { StatTile } from '../../shared/components/stat-tile/stat-tile';
import { Chart } from '../../shared/components/chart/chart';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { EmptyState } from '../../shared/components/empty-state/empty-state';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { ImageZoom } from '../../shared/components/image-zoom/image-zoom';
import { UploadProgress } from '../../shared/components/upload-progress/upload-progress';
import { SectionCard } from '../../shared/components/section-card/section-card';
import { Button } from '../../shared/components/button/button';
import { InputBox } from '../../shared/components/input-box/input-box';
import { FileDrop } from '../../shared/components/file-drop/file-drop';

/** Lazy feature area: players, referees and managers. */
@NgModule({
  declarations: [
    PlayerList,
    PlayerView,
    RefereeList,
    RefereeView,
    ManagerList,
    ManagerView,
    ManagePlayers,
    ManageReferees,
    ManageManagers,
  ],
  imports: [
    PersonsRoutingModule,
    AppCurrencyPipe,
    AppDatePipe,
    AppNumberPipe,
    Breadcrumb,
    Button,
    Chart,
    CommonModule,
    EmptyState,
    ErrorBanner,
    FileDrop,
    GenericListComponent,
    HasRoleDirective,
    ImageZoom,
    InputBox,
    PersonAutocomplete,
    ReactiveFormsModule,
    RouterModule,
    SectionCard,
    Skeleton,
    StatTile,
    UploadProgress,
  ],
})
export class PersonsModule {}