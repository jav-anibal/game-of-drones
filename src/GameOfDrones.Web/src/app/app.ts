import { Component, inject, signal } from '@angular/core';
import { GameApi, Rule } from './game-api';

@Component({
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly api = inject(GameApi);
  protected readonly rules = signal<Rule[]>([]);

  constructor() {
    this.api.getRules().subscribe((rules) => this.rules.set(rules));
  }
}
