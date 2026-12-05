import { Route, UrlSegment } from '@angular/router';
import { routes } from '../app.routes';
import { statisticsRoutes } from './statistics/statistics-routing.module';
import { premiumRoutes } from './premium/premium-routing.module';

describe('feature NgModule routing', () => {
  const lazy = routes.filter((route) => route.loadChildren);
  const lazyChunks = lazy.map((route) => route.loadChildren!.toString());
  const moduleFor = (name: string) => lazy.find((route) => route.loadChildren!.toString().includes(name))!;
  const segments = (url: string) => url.split('/').filter(Boolean).map((path) => new UrlSegment(path, {}));
  const canMatch = (route: Route, url: string) =>
    (route.canMatch ?? []).every((fn) => (fn as (r: Route, s: UrlSegment[]) => boolean)(route, segments(url)));

  it('lazy-loads every feature module from the root router', () => {
    for (const name of [
      'HomeModule', 'GeoModule', 'MatchesModule', 'CompetitionsModule', 'StatisticsModule', 'PremiumModule',
      'MatchActivityModule', 'SelectionModule', 'PersonsModule', 'GalleryModule', 'ClubsModule',
      'FormationsModule', 'AccountModule',
    ]) {
      expect(lazyChunks.some((source) => source.includes(name)), name).toBe(true);
    }
  });

  it('has no standalone loadComponent routes left at the root', () => {
    expect(routes.filter((route) => route.loadComponent).map((route) => route.path)).toEqual([]);
  });

  it('mounts statistics and premium on their own prefix', () => {
    expect(moduleFor('StatisticsModule').path).toBe('statistics');
    expect(moduleFor('PremiumModule').path).toBe('premium');
    expect(statisticsRoutes.map((route) => route.path)).toEqual(['advanced', 'charts', '']);
    expect(premiumRoutes.map((route) => route.path)).toEqual(['result']);
  });

  it('only matches a module mounted at "" for its own URLs', () => {
    const geo = moduleFor('GeoModule');
    expect(canMatch(geo, 'country-list')).toBe(true);
    expect(canMatch(geo, 'stadium/arena')).toBe(true);
    expect(canMatch(geo, 'clubs')).toBe(false);
    expect(canMatch(moduleFor('MatchesModule'), 'manage-statistics/abc')).toBe(true);
    expect(canMatch(moduleFor('ClubsModule'), 'country-list')).toBe(false);
  });

  it('sends unknown URLs to the home page from the last route', () => {
    expect(routes.at(-1)).toEqual({ path: '**', redirectTo: '' });
  });

  it('opens the home page only on the empty URL', () => {
    const home = moduleFor('HomeModule');
    expect(home.path).toBe('');
    expect(home.pathMatch).toBe('full');
  });
});
