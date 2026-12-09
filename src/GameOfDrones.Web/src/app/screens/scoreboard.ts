import { Component, input } from '@angular/core';
import { Match } from '../game-api';

@Component({
  selector: 'app-scoreboard',
  template: `
    <p class="players">
      {{ match().player1Name }} <span aria-hidden="true">·</span> {{ match().player2Name }}
    </p>
    <p class="score">{{ match().score1 }} - {{ match().score2 }}</p>
  `,
  styles: `
    :host {
      display: grid;
      gap: 1.25rem;
    }

    .players {
      font-size: 1.125rem;
      font-weight: 700;
    }

    span {
      margin-inline: 0.5rem;
      color: var(--color-muted);
    }
  `,
})
export class Scoreboard {
  readonly match = input.required<Match>();
}
