import { NgModule } from '@angular/core';
import { GeoRoutingModule } from './geo-routing.module';
import { CountryList } from '../../pages/country-list/country-list';
import { CityList } from '../../pages/city-list/city-list';
import { StadiumList } from '../../pages/stadium-list/stadium-list';
import { StadiumDetail } from '../../pages/stadium-detail/stadium-detail';

/** Lazy feature area: countries, cities and stadiums. */
@NgModule({
  imports: [GeoRoutingModule, CountryList, CityList, StadiumList, StadiumDetail],
})
export class GeoModule {}
