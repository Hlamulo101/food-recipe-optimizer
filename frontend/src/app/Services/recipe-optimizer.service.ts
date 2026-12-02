import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface OptimizationResult {
  peopleFed: number;
  recipes: Record<string, number>;
  ingredientsUsed: Record<string, number>;
  leftovers: Record<string, number>;
}

@Injectable({
  providedIn: 'root',
})
export class RecipeOptimizerService {
  private readonly http = inject(HttpClient);

  optimize(availableIngredients: Record<string, number>) {
    return this.http.post<OptimizationResult>(
      'http://localhost:5115/api/optimize',
      { availableIngredients },
    );
  }
}