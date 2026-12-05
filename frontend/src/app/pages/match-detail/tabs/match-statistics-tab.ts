import { Component, computed, inject } from '@angular/core';
import { MatchPageStore } from '../match-page.store';

@Component({
  selector: 'app-match-statistics-tab',
  standalone: false,
  template: `@if (publicId()) { <app-match-statistics-panel [matchPublicId]="publicId()" /> }`,
})
export class MatchStatisticsTab {
  private store = inject(MatchPageStore);
  publicId = computed(() => this.store.match()?.publicId ?? '');
}
