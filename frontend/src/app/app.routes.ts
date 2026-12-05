import { Routes } from '@angular/router';
import { firstSegmentIn } from './core/guards/feature-match';
import { redirectToMatchTab } from './pages/match-detail/match-redirect.guard';

/**
 * Root routes. Every screen lives in a lazy feature NgModule loaded with loadChildren.
 * Modules whose URLs share one prefix are mounted on it; the others are mounted at ''
 * with a canMatch that lists their first URL segments, so the public URLs stay the same and
 * navigating to a page only waits for the module that owns it.
 */
export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadChildren: () => import('./modules/home/home.module').then((m) => m.HomeModule),
  },
  {
    path: 'statistics',
    loadChildren: () =>
      import('./modules/statistics/statistics.module').then((m) => m.StatisticsModule),
  },
  {
    path: 'premium',
    loadChildren: () => import('./modules/premium/premium.module').then((m) => m.PremiumModule),
  },
  {
    path: 'image-gallery',
    loadChildren: () => import('./modules/gallery/gallery.module').then((m) => m.GalleryModule),
  },
  {
    path: '',
    canMatch: [firstSegmentIn('country-list', 'city-list', 'stadium-list', 'stadium')],
    loadChildren: () => import('./modules/geo/geo.module').then((m) => m.GeoModule),
  },
  {
    path: '',
    canMatch: [firstSegmentIn('matches', 'manage-matches', 'manage-lineup', 'manage-statistics', 'live')],
    loadChildren: () => import('./modules/matches/matches.module').then((m) => m.MatchesModule),
  },
  {
    path: '',
    canMatch: [firstSegmentIn('competitions', 'seasons', 'rounds')],
    loadChildren: () =>
      import('./modules/competitions/competitions.module').then((m) => m.CompetitionsModule),
  },
  {
    path: '',
    canMatch: [firstSegmentIn('match-events', 'manage-events', 'match-reviews', 'manage-polls')],
    loadChildren: () =>
      import('./modules/match-activity/match-activity.module').then((m) => m.MatchActivityModule),
  },
  {
    path: '',
    canMatch: [firstSegmentIn('selection-list', 'selection', 'manage-selections')],
    loadChildren: () =>
      import('./modules/selection/selection.module').then((m) => m.SelectionModule),
  },
  {
    path: '',
    canMatch: [
      firstSegmentIn(
        'player-list', 'player', 'referee-list', 'referee', 'manager-list', 'manager',
        'manage-players', 'manage-referees', 'manage-managers',
      ),
    ],
    loadChildren: () => import('./modules/persons/persons.module').then((m) => m.PersonsModule),
  },
  {
    path: '',
    canMatch: [firstSegmentIn('clubs', 'manage-clubs')],
    loadChildren: () => import('./modules/clubs/clubs.module').then((m) => m.ClubsModule),
  },
  {
    path: '',
    canMatch: [
      firstSegmentIn(
        'formation-mark-list', 'formation-list', 'position-list', 'subposition-list',
        'manage-formation-marks', 'manage-formations',
      ),
    ],
    loadChildren: () =>
      import('./modules/formations/formations.module').then((m) => m.FormationsModule),
  },
  {
    path: '',
    canMatch: [firstSegmentIn('settings', 'profile', 'admin')],
    loadChildren: () => import('./modules/account/account.module').then((m) => m.AccountModule),
  },

  // Old match links that only redirect to a tab of /matches/:slug; they render nothing.
  { path: 'live-matches/:publicId', canActivate: [redirectToMatchTab()], children: [] },
  { path: 'match-polls/:publicId', canActivate: [redirectToMatchTab('polls')], children: [] },
  { path: 'match-statistics/:publicId', canActivate: [redirectToMatchTab('statistics')], children: [] },
  { path: 'match-events/:publicId', canActivate: [redirectToMatchTab()], children: [] },
  { path: 'match-reviews/:publicId', canActivate: [redirectToMatchTab('reviews')], children: [] },

  // Any unknown URL goes back to the home page instead of leaving a blank screen. Must stay last.
  { path: '**', redirectTo: '' },
];
