import { Component, inject } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map, take } from 'rxjs';
import { SettingsService } from './core/services/settings.service';
import { routeAnimations } from './core/animations/motion';
import { TourService } from './core/services/tour.service';

@Component({
  selector: 'app-root',
  standalone: false,
  templateUrl: './app.html',
  styleUrl: './app.css',
  animations: [routeAnimations],
})
export class App {
  private router = inject(Router);
  private settings = inject(SettingsService);

  readonly routeKey = toSignal(
    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      map((event) => event.urlAfterRedirects),
    ),
    { initialValue: this.router.url || '/' },
  );

  constructor() {
    // Start the first-visit tour once the first page has rendered, so the navbar targets exist.
    const tour = inject(TourService);
    this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd), take(1))
      .subscribe(() => setTimeout(() => tour.startIfFirstVisit(), 400));
  }
}
