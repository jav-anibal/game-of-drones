import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface Rule {
  winner: string;
  loser: string;
}

export interface Match {
  id: string;
  player1Name: string;
  player2Name: string;
  round: number;
  score1: number;
  score2: number;
  nextPlayer: string;
  winner: string | null;
}

@Injectable({ providedIn: 'root' })
export class GameApi {
  private readonly http = inject(HttpClient);

  getRules() {
    return this.http.get<Rule[]>('/api/rules');
  }

  createMatch(player1Name: string, player2Name: string) {
    return this.http.post<Match>('/api/matches', { player1Name, player2Name });
  }

  playMove(matchId: string, move: string) {
    return this.http.post<Match>(`/api/matches/${matchId}/moves`, { move });
  }
  addRule(rule: Rule) {
    return this.http.post<Rule>('/api/rules', rule);
  }

  removeRule(rule: Rule) {
    return this.http.delete<void>('/api/rules', {
      params: { winner: rule.winner, loser: rule.loser },
    });
  }
}
