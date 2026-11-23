import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { GameApi, Match, Rule } from './game-api';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {
  private readonly api = inject(GameApi);
  private readonly rules = signal<Rule[]>([]);

  protected readonly match = signal<Match | null>(null);
  protected readonly error = signal('');
  protected readonly moves = computed(() => [
    ...new Set(this.rules().flatMap((rule) => [rule.winner, rule.loser])),
  ]);

  constructor() {
    this.loadRules();
  }

  protected start(player1Name: string, player2Name: string) {
    this.api.createMatch(player1Name, player2Name).subscribe({
      next: (match) => this.showMatch(match),
      error: (response) => this.showError(response),
    });
  }

  protected play(matchId: string, move: string) {
    this.api.playMove(matchId, move).subscribe({
      next: (match) => this.showMatch(match),
      error: (response) => this.showError(response),
    });
  }

  protected newGame() {
    this.match.set(null);
    this.loadRules();
  }

  private loadRules() {
    this.api.getRules().subscribe((rules) => this.rules.set(rules));
  }

  private showMatch(match: Match) {
    this.error.set('');
    this.match.set(match);
  }

  private showError(response: HttpErrorResponse) {
    this.error.set(response.error?.error ?? 'Something went wrong.');
  }
}
