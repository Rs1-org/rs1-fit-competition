import { CanMatchFn } from '@angular/router';

/**
 * Lets a lazy feature module mounted at path '' match only the URLs that belong to it.
 * During navigation the router checks canMatch before it loads the module, so opening
 * /clubs doesn't wait for the geo or competitions chunk just to find out they don't own it.
 * PreloadAllModules (app-routing.module.ts) still fetches every module in the background
 * after the first page has loaded.
 */
export function firstSegmentIn(...paths: string[]): CanMatchFn {
  return (_route, segments) => paths.includes(segments[0]?.path ?? '');
}
