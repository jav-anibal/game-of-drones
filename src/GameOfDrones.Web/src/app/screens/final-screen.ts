import { Component, input, output } from '@angular/core';
import { Match } from '../game-api';
import { Icon } from '../icons';

@Component({
  selector: 'app-final-screen',
  imports: [Icon],
  template: `
    <section class="card">
      <app-icon class="trophy" name="trophy" />
      <h1>{{ match().winner }}</h1>
      <p class="caption">gana la partida</p>
      <p class="score">{{ match().score1 }} - {{ match().score2 }}</p>
      <button class="secondary" (click)="rematch.emit()">
        <app-icon name="replay" />
        Revancha
      </button>
      <button class="text" (click)="leave.emit()">Nueva partida</button>
    </section>
  `,
  styles: `
    .card {
      gap: 0.75rem;
    }

    .trophy {
      --icon-fill: var(--color-gold);
      --icon-stroke: var(--color-gold-edge);
      --icon-stroke-width: 1.25;

      inline-size: 6rem;
      margin-block-end: 0.5rem;
    }

    h1 {
      font-size: 2.5rem;
      font-weight: 800;
      line-height: 1.1;
    }

    .score {
      margin-block: 1rem;
      font-size: 3.5rem;
    }

    .secondary {
      inline-size: 100%;
      font-size: 1.125rem;
    }

    @media (forced-colors: active) {
      .trophy {
        --icon-fill: CanvasText;
      }
    }
  `,
})
export class FinalScreen {
  readonly match = input.required<Match>();
  readonly rematch = output();
  readonly leave = output();
}
