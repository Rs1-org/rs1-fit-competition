import { routes } from '../app.routes';

describe('feature NgModule routing', () => {
  const lazyChunks = routes
    .filter((route) => route.loadChildren)
    .map((route) => route.loadChildren!.toString());

  it('lazy-loads selection, persons and gallery modules from the root router', () => {
    expect(lazyChunks.some((source) => source.includes('SelectionModule'))).toBe(true);
    expect(lazyChunks.some((source) => source.includes('PersonsModule'))).toBe(true);
    expect(lazyChunks.some((source) => source.includes('GalleryModule'))).toBe(true);
  });

  it('lazy-loads geo, matches, competitions, statistics and premium modules from the root router', () => {
    for (const name of ['GeoModule', 'MatchesModule', 'CompetitionsModule', 'StatisticsModule', 'PremiumModule']) {
      expect(lazyChunks.some((source) => source.includes(name)), name).toBe(true);
    }
  });

  it('no longer loads module screens as standalone root routes', () => {
    const moduleOwnedPaths = [
      'country-list', 'city-list', 'stadium-list', 'stadium/:slug',
      'matches', 'matches/:slug', 'manage-matches', 'manage-matches/:slug', 'manage-lineup/:publicId',
      'competitions', 'competitions/:slug', 'seasons/:slug', 'rounds/:slug',
      'statistics', 'statistics/charts', 'statistics/advanced', 'premium/result',
    ];
    const rootPaths = routes.map((route) => route.path);

    for (const path of moduleOwnedPaths) {
      expect(rootPaths, path).not.toContain(path);
    }
  });
});
