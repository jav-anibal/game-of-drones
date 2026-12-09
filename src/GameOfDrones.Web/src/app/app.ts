import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { GameApi, Match, Round, Rule, Wins } from './game-api';
import { FinalScreen } from './screens/final-screen';
import { LobbyScreen, Players } from './screens/lobby-screen';
import { RankingScreen } from './screens/ranking-screen';
import { RoundScreen } from './screens/round-screen';
import { RulesScreen } from './screens/rules-screen';
import { TurnScreen } from './screens/turn-screen';

type Panel = 'rules' | 'ranking';

// Guarda el estado del juego y decide qué pantalla se muestra.
@Component({
  selector: 'app-root',
  imports: [LobbyScreen, RulesScreen, RankingScreen, TurnScreen, RoundScreen, FinalScreen],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  private readonly api = inject(GameApi);

  protected readonly error = signal('');
  protected readonly panel = signal<Panel | null>(null);
  protected readonly rules = signal<Rule[]>([]);
  protected readonly ranking = signal<Wins[] | null>(null);
  protected readonly match = signal<Match | null>(null);

  // Ronda recién terminada; se muestra hasta que los jugadores continúan.
  protected readonly lastRound = signal<Round | null>(null);

  protected readonly moves = computed(() => [
    ...new Set(this.rules().flatMap((rule) => [rule.winner, rule.loser])),
  ]);

  constructor() {
    this.loadRules();
  }

  protected start({ player1Name, player2Name }: Players) {
    this.call(this.api.createMatch(player1Name, player2Name), (match) => {
      this.lastRound.set(null);
      this.match.set(match);
    });
  }

  protected play(match: Match, move: string) {
    this.call(this.api.playMove(match.id, move), (updated) => {
      if (updated.rounds.length > match.rounds.length) {
        this.lastRound.set(updated.rounds.at(-1)!);
      }
      this.match.set(updated);
    });
  }

  protected nextRound() {
    this.lastRound.set(null);
  }

  protected rematch(match: Match) {
    this.start({ player1Name: match.player1Name, player2Name: match.player2Name });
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
      this.ranking.set(null);
      this.call(this.api.getWins(), (ranking) => this.ranking.set(ranking));
    }
  }

  protected closePanel() {
    this.error.set('');
    this.panel.set(null);
  }

  protected addRule(rule: Rule) {
    this.call(this.api.addRule(rule), () => this.loadRules());
  }

  protected removeRule(rule: Rule) {
    this.call(this.api.removeRule(rule), () => this.loadRules());
  }

  private loadRules() {
    this.call(this.api.getRules(), (rules) => this.rules.set(rules));
  }

  // Lanza la petición y muestra el error de la API si falla.
  private call<T>(request: Observable<T>, onSuccess: (value: T) => void) {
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
