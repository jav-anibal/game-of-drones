import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { App } from './app';
import { Match } from './game-api';

const rules = [
  { winner: 'Papel', loser: 'Piedra' },
  { winner: 'Piedra', loser: 'Tijera' },
];

const match: Match = {
  id: '1',
  player1Name: 'Ana',
  player2Name: 'Luis',
  round: 1,
  score1: 0,
  score2: 0,
  nextPlayer: 'Ana',
  winner: null,
  rounds: [],
};

describe('App', () => {
  let fixture: ComponentFixture<App>;
  let http: HttpTestingController;

  const page = () => fixture.nativeElement as HTMLElement;
  const text = () => page().textContent ?? '';
  const click = (label: string) =>
    [...page().querySelectorAll('button')]
      .find((button) => button.textContent?.trim() === label || button.ariaLabel === label)!
      .click();

  const startMatch = (player1Name: string, player2Name: string) => {
    const [player1, player2] = page().querySelectorAll('input');
    player1.value = player1Name;
    player2.value = player2Name;
    click('Jugar');
  };

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    fixture = TestBed.createComponent(App);
    http = TestBed.inject(HttpTestingController);

    http.expectOne('/rules').flush(rules);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  it('empieza una partida con los nombres introducidos', async () => {
    startMatch('Ana', 'Luis');
    const request = http.expectOne('/matches');
    expect(request.request.body).toEqual({ player1Name: 'Ana', player2Name: 'Luis' });
    request.flush(match);
    await fixture.whenStable();

    expect(text()).toContain('Turno de Ana');
    expect(text()).toContain('Ronda 1');
  });

  it('muestra el resultado de la ronda hasta continuar', async () => {
    startMatch('Ana', 'Luis');
    http.expectOne('/matches').flush({ ...match, nextPlayer: 'Luis' });
    await fixture.whenStable();

    click('Tijera');
    const request = http.expectOne('/matches/1/moves');
    expect(request.request.body).toEqual({ move: 'Tijera' });
    request.flush({
      ...match,
      round: 2,
      score1: 1,
      rounds: [{ number: 1, move1: 'Piedra', move2: 'Tijera', winner: 'Ana' }],
    });
    await fixture.whenStable();

    expect(text()).toContain('¡Ana gana la ronda!');

    click('Continuar');
    await fixture.whenStable();

    expect(text()).toContain('Ronda 2');
  });

  it('lista las reglas en su panel', async () => {
    click('Reglas');
    await fixture.whenStable();

    expect(text()).toContain('Papel vence a Piedra');
  });

  it('muestra la clasificación', async () => {
    click('Clasificación');
    http.expectOne('/wins').flush([{ player: 'Ana', wins: 2 }]);
    await fixture.whenStable();

    expect(text()).toContain('Ana');
    expect(text()).toContain('2 victorias');
  });

  it('muestra el error que devuelve la API', async () => {
    startMatch('Ana', 'ana');
    http
      .expectOne('/matches')
      .flush(
        { detail: 'Los jugadores deben tener nombres distintos.' },
        { status: 400, statusText: 'Bad Request' },
      );
    await fixture.whenStable();

    expect(text()).toContain('Los jugadores deben tener nombres distintos.');
  });
});
