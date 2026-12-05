import { Component, computed, inject } from '@angular/core';
import { MatchPageStore } from '../match-page.store';

@Component({
  selector: 'app-match-reviews-tab',
  standalone: false,
  template: `@if (publicId()) { <app-match-review-panel [matchPublicId]="publicId()" /> }`,
})
export class MatchReviewsTab {
  private store = inject(MatchPageStore);
  publicId = computed(() => this.store.match()?.publicId ?? '');
}
