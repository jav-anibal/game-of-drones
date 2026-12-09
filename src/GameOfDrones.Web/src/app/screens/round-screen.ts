import { Component, input, output } from '@angular/core';
import { Match, Round } from '../game-api';
import { Icon, MoveIcon } from '../icons';
import { Scoreboard } from './scoreboard';

@Component({
  selector: 'app-round-screen',
  imports: [Icon, MoveIcon, Scoreboard],
  template: `
    <section class="card">
      <app-scoreboard [match]="match()" />

      <div class="versus">
        <figure>
          <app-move-icon [move]="round().move1" />
          <figcaption>{{ round().move1 }}</figcaption>
        </figure>
        <span>vs</span>
        <figure>
          <app-move-icon [move]="round().move2" />
          <figcaption>{{ round().move2 }}</figcaption>
        </figure>
      </div>

      <p class="outcome" role="status">
        @if (round().winner; as winner) {
          <app-icon name="trophy" />
          ¡{{ winner }} gana la ronda!
        } @else {
          Empate
        }
      </p>

      <button class="primary next" aria-label="Continuar" (click)="next.emit()">
        <app-icon name="arrow-right" />
      </button>
    </section>
  `,
  styles: `
    .card {
      gap: 1rem;
    }

    .versus {
      display: flex;
      gap: 1.5rem;
      align-items: center;
      margin-block: 0.75rem;
    }

    .versus span {
      font-size: 1.5rem;
      font-weight: 800;
    }

    figure {
      display: grid;
      gap: 0.25rem;
      justify-items: center;
      min-inline-size: 5rem;
    }

    app-move-icon {
      inline-size: 4.5rem;
    }

    figcaption {
      font-size: 0.875rem;
      color: var(--color-muted);
    }

    .outcome {
      display: inline-flex;
      gap: 0.5rem;
      align-items: center;
      padding: 0.75rem 1.25rem;
      font-weight: 700;
      color: var(--color-accent);
      background: var(--color-accent-soft);
      border-radius: var(--radius-control);
    }

    .next {
      inline-size: 8rem;
      min-block-size: 3.5rem;
      margin-block-start: 0.5rem;
      border-radius: 999px;

      app-icon {
        inline-size: 1.75rem;
      }
    }
  `,
})
export class RoundScreen {
  readonly match = input.required<Match>();
  readonly round = input.required<Round>();
  readonly next = output();
}
