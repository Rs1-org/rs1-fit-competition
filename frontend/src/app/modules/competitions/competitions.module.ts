import { NgModule } from '@angular/core';
import { CompetitionsRoutingModule } from './competitions-routing.module';
import { CompetitionList } from '../../pages/competition-list/competition-list';
import { CompetitionDetail } from '../../pages/competition-detail/competition-detail';
import { SeasonDetail } from '../../pages/season-detail/season-detail';
import { RoundDetail } from '../../pages/round-detail/round-detail';

/** Lazy feature area: competitions, seasons and rounds. */
@NgModule({
  imports: [CompetitionsRoutingModule, CompetitionList, CompetitionDetail, SeasonDetail, RoundDetail],
})
export class CompetitionsModule {}
