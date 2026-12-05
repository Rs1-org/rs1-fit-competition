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

/** Root module: main.ts bootstraps this with platformBrowser().bootstrapModule(AppModule). */
@NgModule({
  imports: [BrowserModule, AppRoutingModule, App],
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
