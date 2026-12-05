import { NgModule } from '@angular/core';
import { GeoRoutingModule } from './geo-routing.module';
import { CountryList } from '../../pages/country-list/country-list';
import { CityList } from '../../pages/city-list/city-list';
import { StadiumList } from '../../pages/stadium-list/stadium-list';
import { StadiumDetail } from '../../pages/stadium-detail/stadium-detail';
import { CountryForm } from '../../components/country-form/country-form';
import { ReactiveFormsModule } from '@angular/forms';
import { Pagination } from '../../shared/components/pagination/pagination';
import { ImportExportBar } from '../../shared/components/import-export-bar/import-export-bar';
import { AppDatePipe, AppNumberPipe, AppDayLabelPipe } from '../../shared/pipes/regional-format.pipes';
import { FilterCard } from '../../shared/components/filter-card/filter-card';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { EmptyState } from '../../shared/components/empty-state/empty-state';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { Button } from '../../shared/components/button/button';
import { Icon } from '../../shared/components/icon/icon';
import { CityForm } from '../../components/city-form/city-form';
import { StadiumForm } from '../../components/stadium-form/stadium-form';
import { Map } from '../../shared/components/map/map';
import { RouterLink } from '@angular/router';
import { Breadcrumb } from '../../shared/components/breadcrumb/breadcrumb';
import { StatTile } from '../../shared/components/stat-tile/stat-tile';

/** Lazy feature area: countries, cities and stadiums. */
@NgModule({
  declarations: [
    CountryList,
    CityList,
    StadiumList,
    StadiumDetail,
  ],
  imports: [
    GeoRoutingModule,
    AppDatePipe,
    AppDayLabelPipe,
    AppNumberPipe,
    Breadcrumb,
    Button,
    CityForm,
    CountryForm,
    EmptyState,
    ErrorBanner,
    FilterCard,
    Icon,
    ImportExportBar,
    Map,
    Pagination,
    ReactiveFormsModule,
    RouterLink,
    Skeleton,
    StadiumForm,
    StatTile,
  ],
})
export class GeoModule {}
