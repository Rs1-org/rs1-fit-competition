import {
  LOCALE_ID,
  NgModule,
  provideBrowserGlobalErrorListeners,
  provideZonelessChangeDetection,
} from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { AppRoutingModule } from './app-routing.module';
import { App } from './app';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { refreshInterceptor } from './core/interceptors/refresh.interceptors';
import { Navbar } from './shared/components/navbar/navbar';
import { AuthModalComponent } from './features/auth/auth-modal/auth-modal.component';
import { ConfirmDialog } from './shared/components/confirm-dialog/confirm-dialog';
import { ToastHost } from './shared/components/toast/toast';
import { GuidedTour } from './shared/components/guided-tour/guided-tour';

/** Root module: main.ts bootstraps this with platformBrowser().bootstrapModule(AppModule). */
@NgModule({
  declarations: [App],
  imports: [BrowserModule, AppRoutingModule, Navbar, ConfirmDialog, ToastHost, AuthModalComponent, GuidedTour],
  providers: [
    provideZonelessChangeDetection(),
    provideBrowserGlobalErrorListeners(),
    { provide: LOCALE_ID, useValue: 'bs-Latn' },
    provideAnimations(),
    provideHttpClient(withInterceptors([authInterceptor, refreshInterceptor])),
  ],
  bootstrap: [App],
})
export class AppModule {}
