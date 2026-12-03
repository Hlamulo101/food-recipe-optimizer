import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { RecipeOptimizerService, type OptimizationResult } from './Services/recipe-optimizer.service';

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

  readonly sampleIngredients: Record<string, number> = {
    Cucumber: 2,
    Olives: 2,
    Lettuce: 3,
    Meat: 6,
    Tomato: 6,
    Cheese: 8,
    Dough: 10,
  };

  availableIngredients: Record<string, number> = {
    ...this.sampleIngredients,
  };

  readonly result = signal<OptimizationResult | null>(null);
  readonly error = signal('');
  readonly loading = signal(false);

  optimize(): void {
    this.error.set('');
    this.result.set(null);

    const invalidIngredient = Object.entries(this.availableIngredients).find(
      ([, quantity]) => !Number.isInteger(quantity) || quantity < 0,
    );

    if (invalidIngredient) {
      this.error.set(
        `${invalidIngredient[0]} must be a whole number greater than or equal to zero.`,
      );
      return;
    }

    this.loading.set(true);

    this.optimizer.optimize(this.availableIngredients).subscribe({
      next: (result) => {
        this.result.set(result);
        this.loading.set(false);
      },
      error: (requestError: HttpErrorResponse) => {
        console.error('Optimizer request failed:', requestError);
        this.error.set(this.getErrorMessage(requestError));
        this.loading.set(false);
      },
    });
  }

  resetIngredients(): void {
    this.availableIngredients = { ...this.sampleIngredients };
    this.result.set(null);
    this.error.set('');
  }

  entries(values: Record<string, number>): [string, number][] {
    return Object.entries(values);
  }

  private getErrorMessage(error: HttpErrorResponse): string {
    if (error.status === 0) {
      return 'Could not reach the API. Make sure it is running at http://localhost:5115.';
    }

    if (error.status === 400) {
      return error.error?.error ?? 'Check the ingredient quantities and try again.';
    }

    if (error.status >= 500) {
      return `The API encountered an error (HTTP ${error.status}). Check the backend terminal.`;
    }

    return `The request failed (HTTP ${error.status}). Please try again.`;
  }
}
