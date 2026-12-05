import { NgModule } from '@angular/core';
import { ClubsRoutingModule } from './clubs-routing.module';
import { ClubList } from '../../pages/club-list/club-list';
import { ClubDetail } from '../../pages/club-detail/club-detail';
import { ClubForm } from '../../components/club-form/club-form';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Pagination } from '../../shared/components/pagination/pagination';
import { AppDatePipe, AppNumberPipe } from '../../shared/pipes/regional-format.pipes';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { ClubSelections } from '../../components/club-selections/club-selections';

/** Lazy feature area: clubs. */
@NgModule({
  declarations: [
    ClubList,
    ClubDetail,
    ClubForm,
  ],
  imports: [
    ClubsRoutingModule,
    AppDatePipe,
    AppNumberPipe,
    ClubSelections,
    ErrorBanner,
    Pagination,
    ReactiveFormsModule,
    RouterLink,
  ],
})
export class ClubsModule {}
