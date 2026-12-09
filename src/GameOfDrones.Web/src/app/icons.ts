import { Component, computed, input } from '@angular/core';

type IconName =
  'user' | 'play' | 'settings' | 'trophy' | 'arrow-right' | 'arrow-left' | 'replay' | 'close';

@Component({
  selector: 'app-icon',
  template: `
    <svg viewBox="0 0 24 24" aria-hidden="true">
      @switch (name()) {
        @case ('user') {
          <circle cx="12" cy="8" r="4" />
          <path d="M4 21a8 8 0 0 1 16 0" />
        }
        @case ('play') {
          <path class="solid" d="M7 4.5v15l12.5-7.5z" />
        }
        @case ('settings') {
          <path d="M4 7h9M17 7h3M4 17h3M11 17h9" />
          <circle cx="15" cy="7" r="2" />
          <circle cx="9" cy="17" r="2" />
        }
        @case ('trophy') {
          <path d="M7 4h10v5a5 5 0 0 1-10 0z" />
          <path d="M7 6H4a3 3 0 0 0 3 5M17 6h3a3 3 0 0 1-3 5M12 14v3M8 21h8M9 17h6v4H9z" />
        }
        @case ('arrow-right') {
          <path d="M5 12h14M13 6l6 6-6 6" />
        }
        @case ('arrow-left') {
          <path d="M19 12H5M11 6l-6 6 6 6" />
        }
        @case ('replay') {
          <path d="M20 12a8 8 0 1 1-2.34-5.66M20 4v5h-5" />
        }
        @case ('close') {
          <path d="M6 6l12 12M18 6L6 18" />
        }
      }
    </svg>
  `,
  // Las variables permiten a quien usa el icono cambiar relleno y trazo.
  styles: `
    :host {
      display: inline-grid;
      flex: none;
      inline-size: 1.25rem;
    }

    svg {
      fill: var(--icon-fill, none);
      stroke: var(--icon-stroke, currentColor);
      stroke-width: var(--icon-stroke-width, 2);
      stroke-linecap: round;
      stroke-linejoin: round;
    }

    .solid {
      fill: currentColor;
    }
  `,
})
export class Icon {
  readonly name = input.required<IconName>();
}

// Dibujos de los movimientos por defecto; el resto se muestra solo con texto.
const moveShapes: Record<string, 'rock' | 'paper' | 'scissors'> = {
  piedra: 'rock',
  papel: 'paper',
  tijera: 'scissors',
};

@Component({
  selector: 'app-move-icon',
  template: `
    @if (shape(); as shape) {
      <svg viewBox="0 0 48 48" aria-hidden="true">
        @switch (shape) {
          @case ('rock') {
            <path
              class="rock"
              d="M9 31c-2.5-8.5 4-18 13.5-19 8.5-1 15.5 4.5 16.5 12.5.8 7.5-4.5 12.5-13.5 13.5C17.5 39 11 37 9 31z"
            />
            <path d="M16 22c2-3 5-4.5 8-4.5" />
          }
          @case ('paper') {
            <path d="M12 5h16l9 9v29H12z" />
            <path d="M28 5v9h9M18 24h13M18 30h13M18 36h8" />
          }
          @case ('scissors') {
            <circle cx="14" cy="35" r="6" />
            <circle cx="34" cy="35" r="6" />
            <path d="M18 30.5L37 6M30 30.5L11 6" />
          }
        }
      </svg>
    }
  `,
  styles: `
    :host {
      display: grid;
      inline-size: 3.5rem;
      color: var(--color-text);
    }

    svg {
      fill: none;
      stroke: currentColor;
      stroke-width: 2.5;
      stroke-linecap: round;
      stroke-linejoin: round;
    }

    .rock {
      fill: var(--color-rock);
    }
  `,
})
export class MoveIcon {
  readonly move = input.required<string>();

  protected readonly shape = computed(() => moveShapes[this.move().trim().toLowerCase()]);
}
