import { NgModule } from '@angular/core';
import { ClubsRoutingModule } from './clubs-routing.module';
import { ClubList } from '../../pages/club-list/club-list';
import { ClubDetail } from '../../pages/club-detail/club-detail';
import { ClubForm } from '../../components/club-form/club-form';

/** Lazy feature area: clubs. */
@NgModule({
  imports: [ClubsRoutingModule, ClubList, ClubDetail, ClubForm],
})
export class ClubsModule {}
