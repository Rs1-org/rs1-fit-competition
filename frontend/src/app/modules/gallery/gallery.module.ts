import { NgModule } from '@angular/core';
import { GalleryRoutingModule } from './gallery-routing.module';
import { ImageGallery } from '../../pages/image-gallery/image-gallery';
import { UploadProgress } from '../../shared/components/upload-progress/upload-progress';
import { FileDrop } from '../../shared/components/file-drop/file-drop';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { EmptyState } from '../../shared/components/empty-state/empty-state';

/** Lazy feature area: competition image gallery. */
@NgModule({
  declarations: [
    ImageGallery,
  ],
  imports: [
    GalleryRoutingModule,
    EmptyState,
    ErrorBanner,
    FileDrop,
    Skeleton,
    UploadProgress,
  ],
})
export class GalleryModule {}