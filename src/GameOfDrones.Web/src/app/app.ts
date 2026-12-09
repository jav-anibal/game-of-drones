import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { GameApi, Match, Round, Rule, Wins } from './game-api';
import { Icon, MoveIcon } from './icons';

type Panel = 'rules' | 'ranking' | null;

@Component({
  selector: 'app-root',
  imports: [Icon, MoveIcon],
  templateUrl: './app.html',
})
export class App {
  private readonly api = inject(GameApi);

  protected readonly rules = signal<Rule[]>([]);
  // Nulo mientras se carga la clasificación.
  protected readonly wins = signal<Wins[] | null>(null);
  protected readonly match = signal<Match | null>(null);
  protected readonly panel = signal<Panel>(null);
  protected readonly error = signal('');

  // Ronda recién terminada, visible hasta que los jugadores continúan.
  protected readonly lastRound = signal<Round | null>(null);

  protected readonly moves = computed(() => [
    ...new Set(this.rules().flatMap((rule) => [rule.winner, rule.loser])),
  ]);

  constructor() {
    this.loadRules();
  }

  protected start(player1Name: string, player2Name: string) {
    this.run(this.api.createMatch(player1Name, player2Name), (match) => {
      this.lastRound.set(null);
      this.match.set(match);
    });
  }

  protected play(matchId: string, move: string) {
    const playedRounds = this.match()?.rounds.length ?? 0;

    this.run(this.api.playMove(matchId, move), (match) => {
      if (match.rounds.length > playedRounds) {
        this.lastRound.set(match.rounds[match.rounds.length - 1]);
      }
      this.match.set(match);
    });
  }

  protected continue() {
    this.lastRound.set(null);
  }

  protected rematch(match: Match) {
    this.start(match.player1Name, match.player2Name);
  }

  protected leave() {
    this.match.set(null);
    this.lastRound.set(null);
    this.loadRules();
  }

  protected openPanel(panel: Panel) {
    this.error.set('');
    this.panel.set(panel);

    if (panel === 'ranking') {
      this.wins.set(null);
      this.run(this.api.getWins(), (wins) => this.wins.set(wins));
    }
  }

  protected addRule(winner: string, loser: string) {
    this.run(this.api.addRule({ winner, loser }), () => this.loadRules());
  }

  protected removeRule(rule: Rule) {
    this.run(this.api.removeRule(rule), () => this.loadRules());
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
