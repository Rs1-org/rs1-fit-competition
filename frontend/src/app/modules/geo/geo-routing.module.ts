import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CountryList } from '../../pages/country-list/country-list';
import { CityList } from '../../pages/city-list/city-list';
import { StadiumList } from '../../pages/stadium-list/stadium-list';
import { StadiumDetail } from '../../pages/stadium-detail/stadium-detail';

const routes: Routes = [
  { path: 'country-list', component: CountryList },
  { path: 'city-list', component: CityList },
  { path: 'stadium-list', component: StadiumList },
  { path: 'stadium/:slug', component: StadiumDetail },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class GeoRoutingModule {}
