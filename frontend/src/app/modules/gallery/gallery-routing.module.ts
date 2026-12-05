import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminModeratorGuard } from '../../core/guards/admin-moderator.guard';
import { ImageGallery } from '../../pages/image-gallery/image-gallery';

/** Mounted at /image-gallery by the root router. */
export const galleryRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    canActivate: [AdminModeratorGuard],
    component: ImageGallery,
  },
];

@NgModule({
  imports: [RouterModule.forChild(galleryRoutes)],
  exports: [RouterModule],
})
export class GalleryRoutingModule {}
