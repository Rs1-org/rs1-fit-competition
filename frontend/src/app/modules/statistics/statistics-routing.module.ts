import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Statistics } from '../../pages/statistics/statistics';
import { StatisticsCharts } from '../../pages/statistics/statistics-charts';
import { AdvancedStatistics } from '../../pages/advanced-statistics/advanced-statistics';

const routes: Routes = [
  { path: 'statistics/advanced', component: AdvancedStatistics },
  { path: 'statistics/charts', component: StatisticsCharts },
  { path: 'statistics', component: Statistics },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class StatisticsRoutingModule {}
