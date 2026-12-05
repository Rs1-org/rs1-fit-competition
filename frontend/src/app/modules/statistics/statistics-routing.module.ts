import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Statistics } from '../../pages/statistics/statistics';
import { StatisticsCharts } from '../../pages/statistics/statistics-charts';
import { AdvancedStatistics } from '../../pages/advanced-statistics/advanced-statistics';

/** Mounted at /statistics by the root router. */
export const statisticsRoutes: Routes = [
  { path: 'advanced', component: AdvancedStatistics },
  { path: 'charts', component: StatisticsCharts },
  { path: '', pathMatch: 'full', component: Statistics },
];

@NgModule({
  imports: [RouterModule.forChild(statisticsRoutes)],
  exports: [RouterModule],
})
export class StatisticsRoutingModule {}
