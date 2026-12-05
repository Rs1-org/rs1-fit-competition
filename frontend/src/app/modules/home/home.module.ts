import { NgModule } from '@angular/core';
import { HomeRoutingModule } from './home-routing.module';
import { Home } from '../../pages/home/home';

/** Lazy feature area: the home page. */
@NgModule({
  imports: [HomeRoutingModule, Home],
})
export class HomeModule {}
