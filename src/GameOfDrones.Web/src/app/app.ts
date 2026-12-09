import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { GameApi, Match, Rule, Wins } from './game-api';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {
  private readonly api = inject(GameApi);

  // Debe coincidir con Match.ScoreToWin en el dominio.
  protected readonly scoreToWin = 3;
  protected readonly pips = Array.from({ length: this.scoreToWin }, (_, i) => i);

  protected readonly rules = signal<Rule[]>([]);
  protected readonly wins = signal<Wins[]>([]);
  protected readonly match = signal<Match | null>(null);
  protected readonly error = signal('');

  protected readonly moves = computed(() => [
    ...new Set(this.rules().flatMap((rule) => [rule.winner, rule.loser])),
  ]);

  constructor() {
    this.loadLobby();
  }

  protected start(player1Name: string, player2Name: string) {
    this.run(this.api.createMatch(player1Name, player2Name), (match) => this.match.set(match));
  }

  protected play(matchId: string, move: string) {
    this.run(this.api.playMove(matchId, move), (match) => this.match.set(match));
  }

  protected newGame() {
    this.match.set(null);
    this.loadLobby();
  }

  protected addRule(winner: string, loser: string) {
    this.run(this.api.addRule({ winner, loser }), () => this.loadRules());
  }

  protected removeRule(rule: Rule) {
    this.run(this.api.removeRule(rule), () => this.loadRules());
  }

  private loadLobby() {
    this.loadRules();
    this.run(this.api.getWins(), (wins) => this.wins.set(wins));
  }

  private loadRules() {
    this.run(this.api.getRules(), (rules) => this.rules.set(rules));
  }

  private run<T>(request: Observable<T>, onSuccess: (value: T) => void) {
    request.subscribe({
      next: (value) => {
        this.error.set('');
        onSuccess(value);
      },
      error: (response: HttpErrorResponse) =>
        this.error.set(response.error?.detail ?? 'No se ha podido conectar con el servidor.'),
    });
  }
}
