import { NgModule } from '@angular/core';
import { StatisticsRoutingModule } from './statistics-routing.module';
import { Statistics } from '../../pages/statistics/statistics';
import { StatisticsCharts } from '../../pages/statistics/statistics-charts';
import { AdvancedStatistics } from '../../pages/advanced-statistics/advanced-statistics';

/** Lazy feature area: statistics tables, charts and premium advanced statistics. */
@NgModule({
  imports: [StatisticsRoutingModule, Statistics, StatisticsCharts, AdvancedStatistics],
})
export class StatisticsModule {}
