import { FormControl, FormGroup } from '@angular/forms';
import {
  futureDateValidator,
  scoreByStatusValidator,
  scoreRuleFor,
  scoresValidator,
  teamsDifferValidator,
  toLocalInputValue,
} from './match-form.validators';

const scores = (homeScore: number | null, awayScore: number | null, halfHomeScore: number | null, halfAwayScore: number | null) =>
  new FormGroup({
    homeScore: new FormControl(homeScore),
    awayScore: new FormControl(awayScore),
    halfHomeScore: new FormControl(halfHomeScore),
    halfAwayScore: new FormControl(halfAwayScore),
  });

describe('match form validators (mirror the backend rules)', () => {
  it('rejects the same home and away team, allows empty teams', () => {
    const group = (home: string, away: string) =>
      new FormGroup({ homeSelectionPublicId: new FormControl(home), awaySelectionPublicId: new FormControl(away) });
    expect(teamsDifferValidator(group('a', 'a'))).toEqual({ sameTeams: true });
    expect(teamsDifferValidator(group('a', 'b'))).toBeNull();
    expect(teamsDifferValidator(group('', ''))).toBeNull();
  });

  it('maps seeded status slugs and names to the score rule', () => {
    expect(scoreRuleFor('scheduled')).toBe('notAllowed');
    expect(scoreRuleFor('Postponed')).toBe('notAllowed');
    expect(scoreRuleFor('cancelled')).toBe('notAllowed');
    expect(scoreRuleFor('live')).toBe('optional');
    expect(scoreRuleFor('half-time')).toBe('optional');
    expect(scoreRuleFor('HalfTime')).toBe('optional');
    expect(scoreRuleFor('finished')).toBe('required');
    expect(scoreRuleFor(undefined)).toBe('unknown');
  });

  it('ties the score to the status like UpdateMatchCommandValidator', () => {
    const slugs: Record<string, string> = { s: 'scheduled', l: 'live', h: 'half-time', f: 'finished', c: 'cancelled' };
    const validator = scoreByStatusValidator((id) => slugs[id]);
    const group = (status: string, home: number | null, away: number | null, halfHome: number | null = null) =>
      new FormGroup({
        statusPublicId: new FormControl(status),
        homeScore: new FormControl(home),
        awayScore: new FormControl(away),
        halfHomeScore: new FormControl(halfHome),
        halfAwayScore: new FormControl<number | null>(halfHome === null ? null : 0),
      });

    expect(validator(group('s', 1, 0))).toEqual({ scoreNotAllowed: true });
    expect(validator(group('c', null, null, 0))).toEqual({ scoreNotAllowed: true });
    expect(validator(group('s', null, null))).toBeNull();
    expect(validator(group('l', 1, 0))).toBeNull();
    expect(validator(group('h', null, null))).toBeNull();
    expect(validator(group('f', null, null))).toEqual({ scoreRequired: true });
    expect(validator(group('f', null, null, 1))).toEqual({ scoreRequired: true });
    expect(validator(group('f', 0, 0))).toBeNull();
    // Status options not loaded yet: no rule, the backend still checks.
    expect(validator(group('unknown', 1, 0))).toBeNull();
  });

  it('requires score pairs and keeps half-time within full time', () => {
    expect(scoresValidator(scores(2, 1, 1, 0))).toBeNull();
    expect(scoresValidator(scores(null, null, null, null))).toBeNull();
    expect(scoresValidator(scores(2, null, null, null))).toEqual({ scorePair: true });
    expect(scoresValidator(scores(2, 1, 1, null))).toEqual({ halfScorePair: true });
    expect(scoresValidator(scores(1, 1, 2, 0))).toEqual({ halfAboveFull: true });
    // 0 is a real score, not "missing".
    expect(scoresValidator(scores(0, 0, 0, 0))).toBeNull();
  });

  it('only accepts a future kick-off for a new match', () => {
    expect(futureDateValidator(new FormControl('2000-01-01T12:00'))).toEqual({ pastDate: true });
    expect(futureDateValidator(new FormControl('2999-01-01T12:00'))).toBeNull();
    expect(futureDateValidator(new FormControl(''))).toBeNull();
  });

  it('converts an API instant to a datetime-local value and back', () => {
    const local = toLocalInputValue('2026-10-30T16:05:00Z');
    expect(local).toMatch(/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}$/);
    expect(new Date(local).toISOString()).toBe('2026-10-30T16:05:00.000Z');
    expect(toLocalInputValue(null)).toBe('');
  });
});
