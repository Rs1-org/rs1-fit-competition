import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';
import { AdminModeratorGuard } from './core/guards/admin-moderator.guard';
import { adminGuard } from './core/guards/admin.guard';
import { redirectToMatchTab } from './pages/match-detail/match-redirect.guard';

export const routes: Routes = [
  {
    path: '',
    loadChildren: () =>
      import('./modules/selection/selection.module').then((m) => m.SelectionModule),
  },
  {
    path: '',
    loadChildren: () => import('./modules/persons/persons.module').then((m) => m.PersonsModule),
  },
  {
    path: '',
    loadChildren: () => import('./modules/gallery/gallery.module').then((m) => m.GalleryModule),
  },
  {
    path: '',
    loadChildren: () => import('./modules/geo/geo.module').then((m) => m.GeoModule),
  },
  {
    path: '',
    loadChildren: () => import('./modules/matches/matches.module').then((m) => m.MatchesModule),
  },
  {
    path: '',
    loadChildren: () =>
      import('./modules/competitions/competitions.module').then((m) => m.CompetitionsModule),
  },
  {
    path: '',
    loadChildren: () =>
      import('./modules/statistics/statistics.module').then((m) => m.StatisticsModule),
  },
  {
    path: '',
    loadChildren: () => import('./modules/premium/premium.module').then((m) => m.PremiumModule),
  },
  { path: 'manage-polls/:matchPublicId', canActivate: [AdminModeratorGuard], loadComponent: () => import('./components/poll-form/poll-form').then(m => m.PollForm) },
  { path: 'live', loadComponent: () => import('./pages/live/live').then((m) => m.LiveTable) },
  { path: 'live-matches/:publicId', canActivate: [redirectToMatchTab()], children: [] },
  { path: 'match-polls/:publicId', canActivate: [redirectToMatchTab('polls')], children: [] },
  { path: 'match-statistics/:publicId', canActivate: [redirectToMatchTab('statistics')], children: [] },
  { path: 'manage-statistics/:matchPublicId', canActivate: [AdminModeratorGuard], loadComponent: () => import('./components/statistic-form/statistic-form').then(m => m.StatisticForm) },
  { path: 'match-events', loadComponent: () => import('./pages/match-events/match-events').then(m => m.MatchEvents) },
  { path: 'match-events/:publicId', canActivate: [redirectToMatchTab()], children: [] },
  { path: 'manage-events/:id', canActivate: [AdminModeratorGuard], loadComponent: () => import('./components/match-event-form/match-event-form').then(m => m.MatchEventForm) },
  { path: 'match-reviews', loadComponent: () => import('./pages/match-reviews/review-matches').then(m => m.ReviewMatches) },
  { path: 'match-reviews/:publicId', canActivate: [redirectToMatchTab('reviews')], children: [] },
  {
    path: 'admin/users',
    canActivate: [adminGuard],
    loadComponent: () => import('./pages/admin-users/admin-users').then(m => m.AdminUsers),
  },
  {
    path: 'clubs',
    loadComponent: () => import('./pages/club-list/club-list').then(m => m.ClubList),
  },
  {
    path: 'clubs/:slug',
    loadComponent: () => import('./pages/club-detail/club-detail').then(m => m.ClubDetail),
  },
  {
    path: 'manage-clubs',
    canActivate: [AdminModeratorGuard],
    loadComponent: () => import('./components/club-form/club-form').then(m => m.ClubForm),
  },
  {
    path: 'manage-clubs/:slug',
    canActivate: [AdminModeratorGuard],
    loadComponent: () => import('./components/club-form/club-form').then(m => m.ClubForm),
  },
  {
    path: '',
    loadComponent: () => import('./pages/home/home').then((m) => m.Home),
  },
  {
    path: 'manage-formation-marks',
    canActivate: [AdminModeratorGuard],
    loadComponent: () =>
      import('./components/formation-mark-form/formation-mark-form').then((m) => m.FormationMarkForm),
  },
  {
    path: 'manage-formation-marks/:slug',
    canActivate: [AdminModeratorGuard],
    loadComponent: () =>
      import('./components/formation-mark-form/formation-mark-form').then((m) => m.FormationMarkForm),
  },
  {
    path: 'manage-formations',
    canActivate: [AdminModeratorGuard],
    loadComponent: () =>
      import('./components/formation-form/formation-form').then((m) => m.FormationForm),
  },
  {
    path: 'manage-formations/:slug',
    canActivate: [AdminModeratorGuard],
    loadComponent: () =>
      import('./components/formation-form/formation-form').then((m) => m.FormationForm),
  },
  {
    path: 'formation-mark-list',
    loadComponent: () =>
      import('./pages/formation-mark-list/formation-mark-list').then((m) => m.FormationMarkList),
  },
  {
    path: 'formation-list',
    loadComponent: () =>
      import('./pages/formation-list/formation-list').then((m) => m.FormationList),
  },
  {
    path: 'position-list',
    loadComponent: () =>
      import('./pages/position-list/position-list').then((m) => m.PositionList),
  },
  {
    path: 'subposition-list',
    loadComponent: () =>
      import('./pages/subposition-list/subposition-list').then((m) => m.SubPositionList),
  },
  {
    path: 'settings',
    loadComponent: () => import('./pages/settings/settings').then((m) => m.Settings),
    canActivate: [AuthGuard],
  },
  {
    path: 'profile',
    loadComponent: () =>
      import('./features/profile/profile.component').then(
        (m) => m.ProfileComponent,
      ),
    canActivate: [AuthGuard],
  },
];
