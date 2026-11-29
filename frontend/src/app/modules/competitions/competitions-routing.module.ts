import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CompetitionList } from '../../pages/competition-list/competition-list';
import { CompetitionDetail } from '../../pages/competition-detail/competition-detail';
import { SeasonDetail } from '../../pages/season-detail/season-detail';
import { RoundDetail } from '../../pages/round-detail/round-detail';

const routes: Routes = [
  { path: 'competitions', component: CompetitionList },
  { path: 'competitions/:slug', component: CompetitionDetail },
  { path: 'seasons/:slug', component: SeasonDetail },
  { path: 'rounds/:slug', component: RoundDetail },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class CompetitionsRoutingModule {}
