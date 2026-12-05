import { Component, computed, inject } from '@angular/core';
import { LineupPlayer } from '../../../core/models/lineup';
import { MatchPageStore } from '../match-page.store';

@Component({
  selector: 'app-match-lineups-tab',
  standalone: false,
  templateUrl: './match-lineups-tab.html',
  styleUrl: './match-lineups-tab.css',
})
export class MatchLineupsTab {
  private store = inject(MatchPageStore);
  match = this.store.match;
  lineup = this.store.lineup;
  announced = computed(() => {
    const sheet = this.lineup();
    return !!sheet && sheet.home.length + sheet.away.length > 0;
  });

  starters(players: LineupPlayer[]): LineupPlayer[] {
    return players.filter((player) => player.isStarter);
  }

  substitutes(players: LineupPlayer[]): LineupPlayer[] {
    return players.filter((player) => !player.isStarter);
  }
}
