import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import {
  OptimizationResult,
  RecipeOptimizerService,
} from './Services/recipe-optimizer.service';

@Component({
  selector: 'app-root',
  imports: [FormsModule, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly optimizer = inject(RecipeOptimizerService);

  readonly ingredientNames = [
    'Cucumber',
    'Olives',
    'Lettuce',
    'Meat',
    'Tomato',
    'Cheese',
    'Dough',
  ];

  availableIngredients: Record<string, number> = {
    Cucumber: 2,
    Olives: 2,
    Lettuce: 3,
    Meat: 6,
    Tomato: 6,
    Cheese: 8,
    Dough: 10,
  };

  readonly result = signal<OptimizationResult | null>(null);
  readonly error = signal('');
  readonly loading = signal(false);

  optimize(): void {
    this.loading.set(true);
    this.error.set('');
    this.result.set(null);

    this.optimizer.optimize(this.availableIngredients).subscribe({
      next: (result) => {
        this.result.set(result);
        this.loading.set(false);
      },
      error: (error) => {
        console.error('Optimizer request failed:', error);
        this.error.set('Could not reach the API. Check that the backend is running.');
        this.loading.set(false);
      },
    });
  }

  entries(values: Record<string, number>): [string, number][] {
    return Object.entries(values);
  }
}
