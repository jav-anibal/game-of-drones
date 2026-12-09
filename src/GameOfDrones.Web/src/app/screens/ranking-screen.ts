import { Component, input, output } from '@angular/core';
import { Wins } from '../game-api';
import { Icon } from '../icons';

@Component({
  selector: 'app-ranking-screen',
  imports: [Icon],
  template: `
    <section class="card panel">
      <header>
        <button class="icon-button" aria-label="Volver" (click)="back.emit()">
          <app-icon name="arrow-left" />
        </button>
        <h2>Clasificación</h2>
      </header>

      @if (ranking(); as ranking) {
        @if (ranking.length) {
          <ol class="list">
            @for (entry of ranking; track entry.player) {
              <li>
                {{ entry.player }}
                <span>{{ entry.wins }} {{ entry.wins === 1 ? 'victoria' : 'victorias' }}</span>
              </li>
            }
          </ol>
        } @else {
          <p class="empty">Todavía no hay partidas terminadas.</p>
        }
      }
    </section>
  `,
  styles: `
    ol {
      counter-reset: rank;
    }

    li {
      counter-increment: rank;
      justify-content: start;
    }

    li::before {
      content: counter(rank);
      inline-size: 1.5rem;
      font-weight: 700;
      color: var(--color-accent);
    }

    li span {
      margin-inline-start: auto;
      color: var(--color-muted);
    }
  `,
})
export class RankingScreen {
  // Nulo mientras se carga.
  readonly ranking = input.required<Wins[] | null>();
  readonly back = output();
}
