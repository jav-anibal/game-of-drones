import { Component, input, output } from '@angular/core';
import { Match } from '../game-api';
import { MoveIcon } from '../icons';
import { Scoreboard } from './scoreboard';

@Component({
  selector: 'app-turn-screen',
  imports: [MoveIcon, Scoreboard],
  template: `
    <section class="card">
      <app-scoreboard [match]="match()" />
      <p class="caption">Ronda {{ match().round }}</p>
      <p class="turn" aria-live="polite">
        Turno de <strong>{{ match().nextPlayer }}</strong>
      </p>

      <div class="moves">
        @for (move of moves(); track move) {
          <button (click)="play.emit(move)">
            <app-move-icon [move]="move" />
            {{ move }}
          </button>
        }
      </div>

      <button class="text" (click)="leave.emit()">Abandonar</button>
    </section>
  `,
  styles: `
    .card {
      gap: 1rem;
    }

    strong {
      color: var(--color-accent);
    }

    .moves {
      display: grid;
      gap: 0.75rem;
      grid-template-columns: repeat(auto-fit, minmax(5.5rem, 1fr));
      inline-size: 100%;
      margin-block: 0.5rem;
    }

    .moves button {
      flex-direction: column;
      gap: 0.25rem;
      padding: 1rem 0.5rem 0.75rem;
      font-size: 0.875rem;
      font-weight: 500;
      color: var(--color-muted);
      background: var(--color-surface);
      border: 1px solid var(--color-border);
      box-shadow: 0 2px 6px oklch(20% 0.05 285 / 0.06);

      &:hover {
        color: var(--color-accent);
        background: var(--color-accent-soft);
        border-color: var(--color-accent);
      }
    }
  `,
})
export class TurnScreen {
  readonly match = input.required<Match>();
  readonly moves = input.required<string[]>();
  readonly play = output<string>();
  readonly leave = output();
}
