import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
export interface Rule {
  winner: string;
  loser: string;
}

@Injectable({ providedIn: 'root' })
export class GameApi {
  private readonly http = inject(HttpClient);

  getRules() {
    return this.http.get<Rule[]>('/api/rules');
  }
}
