import { Component, output } from '@angular/core';
import { Icon } from '../icons';

export interface Players {
  player1Name: string;
  player2Name: string;
}

@Component({
  selector: 'app-lobby-screen',
  imports: [Icon],
  template: `
    <section class="card">
      <div class="toolbar">
        <button class="icon-button" aria-label="Clasificación" (click)="openRanking.emit()">
          <app-icon name="trophy" />
        </button>
        <button class="icon-button" aria-label="Reglas" (click)="openRules.emit()">
          <app-icon name="settings" />
        </button>
      </div>

      <h1>Game of Drones</h1>
      <p class="caption">Piedra · Papel · Tijera</p>

      <form (submit)="submit($event, player1.value, player2.value)">
        <label>
          <app-icon name="user" />
          <input
            #player1
            placeholder="Jugador 1"
            aria-label="Jugador 1"
            autocomplete="off"
            required
          />
        </label>
        <label>
          <app-icon name="user" />
          <input
            #player2
            placeholder="Jugador 2"
            aria-label="Jugador 2"
            autocomplete="off"
            required
          />
        </label>
        <button class="primary" type="submit">
          <app-icon name="play" />
          Jugar
        </button>
      </form>
    </section>
  `,
  styles: `
    .card {
      padding-block-start: 4rem;
    }

    .toolbar {
      position: absolute;
      inset-block-start: 1rem;
      inset-inline-end: 1rem;
      display: flex;
    }

    h1 {
      font-size: clamp(2rem, 9vw, 2.5rem);
      font-weight: 800;
      line-height: 1.1;
      letter-spacing: -0.02em;
    }

    .caption {
      margin-block-start: -0.75rem;
    }

    form {
      display: grid;
      gap: 0.75rem;
      inline-size: 100%;
      margin-block-start: 0.5rem;
    }

    label {
      position: relative;
    }

    label app-icon {
      position: absolute;
      inset-block-start: 50%;
      inset-inline-start: 1rem;
      color: var(--color-muted);
      translate: 0 -50%;
    }

    input {
      padding-inline-start: 3rem;
    }

    .primary {
      margin-block-start: 0.75rem;
      font-size: 1.125rem;
    }
  `,
})
export class LobbyScreen {
  readonly start = output<Players>();
  readonly openRules = output();
  readonly openRanking = output();

  protected submit(event: Event, player1Name: string, player2Name: string) {
    event.preventDefault();
    this.start.emit({ player1Name, player2Name });
  }
}
