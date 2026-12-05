import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Home } from '../../pages/home/home';

/** Mounted at the root URL (path '', pathMatch 'full'). */
export const homeRoutes: Routes = [{ path: '', component: Home }];

@NgModule({
  imports: [RouterModule.forChild(homeRoutes)],
  exports: [RouterModule],
})
export class HomeRoutingModule {}
