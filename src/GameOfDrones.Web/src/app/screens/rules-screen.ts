import { Component, input, output } from '@angular/core';
import { Rule } from '../game-api';
import { Icon } from '../icons';

@Component({
  selector: 'app-rules-screen',
  imports: [Icon],
  template: `
    <section class="card panel">
      <header>
        <button class="icon-button" aria-label="Volver" (click)="back.emit()">
          <app-icon name="arrow-left" />
        </button>
        <h2>Reglas</h2>
      </header>

      <ul class="list">
        @for (rule of rules(); track rule.winner + rule.loser) {
          <li>
            <span>
              <strong>{{ rule.winner }}</strong> vence a <strong>{{ rule.loser }}</strong>
            </span>
            <button
              class="icon-button"
              [attr.aria-label]="'Quitar regla: ' + rule.winner + ' vence a ' + rule.loser"
              (click)="remove.emit(rule)"
            >
              <app-icon name="close" />
            </button>
          </li>
        } @empty {
          <li class="empty">Añade al menos una regla para jugar.</li>
        }
      </ul>

      <form (submit)="submit($event, winner.value, loser.value)">
        <input #winner placeholder="Ganador" aria-label="Movimiento ganador" required />
        <span>vence a</span>
        <input #loser placeholder="Perdedor" aria-label="Movimiento perdedor" required />
        <button class="secondary" type="submit">Añadir</button>
      </form>
    </section>
  `,
  styles: `
    form {
      display: grid;
      grid-template-columns: 1fr auto 1fr;
      gap: 0.5rem;
      align-items: center;
    }

    form span {
      font-size: 0.875rem;
      color: var(--color-muted);
    }

    form button {
      grid-column: 1 / -1;
    }
  `,
})
export class RulesScreen {
  readonly rules = input.required<Rule[]>();
  readonly add = output<Rule>();
  readonly remove = output<Rule>();
  readonly back = output();

  protected submit(event: Event, winner: string, loser: string) {
    event.preventDefault();
    this.add.emit({ winner, loser });
  }
}
