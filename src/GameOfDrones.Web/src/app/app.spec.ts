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
  round: 2,
  score1: 1,
  score2: 0,
  nextPlayer: 'Ana',
  winner: null,
  rounds: [{ number: 1, move1: 'Papel', move2: 'Piedra', winner: 'Ana' }],
};

describe('App', () => {
  let fixture: ComponentFixture<App>;
  let http: HttpTestingController;

  const text = () => (fixture.nativeElement as HTMLElement).textContent ?? '';
  const click = (label: string) =>
    [...(fixture.nativeElement as HTMLElement).querySelectorAll('button')]
      .find((button) => button.textContent?.trim() === label)!
      .click();

  const startMatch = (player1Name: string, player2Name: string) => {
    const [player1, player2] = (fixture.nativeElement as HTMLElement).querySelectorAll('input');
    player1.value = player1Name;
    player2.value = player2Name;
    click('Empezar');
  };

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    fixture = TestBed.createComponent(App);
    http = TestBed.inject(HttpTestingController);

    http.expectOne('/rules').flush(rules);
    http.expectOne('/wins').flush([{ player: 'Ana', wins: 2 }]);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  it('muestra las reglas y la clasificación', () => {
    expect(text()).toContain('Papel vence a Piedra');
    expect(text()).toContain('Clasificación');
  });

  it('empieza una partida con los nombres introducidos', async () => {
    startMatch('Ana', 'Luis');
    const request = http.expectOne('/matches');
    expect(request.request.body).toEqual({ player1Name: 'Ana', player2Name: 'Luis' });
    request.flush(match);
    await fixture.whenStable();

    expect(text()).toContain('Turno de Ana');
    expect(text()).toContain('Ronda 2');
  });

  it('ofrece un botón por cada movimiento y envía la jugada', async () => {
    startMatch('Ana', 'Luis');
    http.expectOne('/matches').flush(match);
    await fixture.whenStable();

    click('Tijera');
    const request = http.expectOne('/matches/1/moves');
    expect(request.request.body).toEqual({ move: 'Tijera' });
    request.flush({ ...match, nextPlayer: 'Luis' });
    await fixture.whenStable();

    expect(text()).toContain('Turno de Luis');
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
