import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { GameApi, Match, Rule } from './game-api';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {
  private readonly api = inject(GameApi);
  protected readonly rules = signal<Rule[]>([]);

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

  protected addRule(winner: string, loser: string) {
    this.api.addRule({ winner, loser }).subscribe({
      next: () => this.rulesChanged(),
      error: (response) => this.showError(response),
    });
  }

  protected removeRule(rule: Rule) {
    this.api.removeRule(rule).subscribe({
      next: () => this.rulesChanged(),
      error: (response) => this.showError(response),
    });
  }

  private loadRules() {
    this.api.getRules().subscribe((rules) => this.rules.set(rules));
  }

  private showMatch(match: Match) {
    this.error.set('');
    this.match.set(match);
  }
  private rulesChanged() {
    this.error.set('');
    this.loadRules();
  }

  private showError(response: HttpErrorResponse) {
    this.error.set(response.error?.error ?? 'Something went wrong.');
  }
}
