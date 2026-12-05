import { Component, computed, inject } from '@angular/core';
import { MatchPageStore } from '../match-page.store';

@Component({
  selector: 'app-match-polls-tab',
  standalone: false,
  template: `@if (publicId()) { <app-match-polls [matchPublicId]="publicId()" /> }`,
})
export class MatchPollsTab {
  private store = inject(MatchPageStore);
  publicId = computed(() => this.store.match()?.publicId ?? '');
}
