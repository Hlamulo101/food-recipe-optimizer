# Food Recipe Optimizer

A full-stack application that determines the combination of recipes that feeds the most people using the available ingredients. The API is built with C# and ASP.NET Core; the user interface is built with Angular.

## Features

- Calculates an optimal whole-number quantity of each recipe.
- Reports the maximum number of people fed.
- Shows ingredients used and the remaining inventory.
- Accepts available ingredient quantities from the Angular interface.

## Technology

- .NET 10 / ASP.NET Core Minimal API
- Angular 22
- xUnit for backend unit tests

## Repository structure

```text
backend/
  MealOptimizerApi/          ASP.NET Core API and recipe optimization logic
  MealOptimizerApi.Tests/    xUnit tests
  MealOptimizer.slnx          .NET solution
frontend/                     Angular application
```

## Prerequisites

- .NET 10 SDK
- Node.js and npm versions supported by the installed Angular CLI
- Git

Check the installed tools with:

```powershell
dotnet --version
node --version
npm --version
```

## Run locally

Run the API and frontend in separate VS Code terminals from the repository root.

### 1. Start the API

```powershell
cd backend
dotnet restore MealOptimizer.slnx
dotnet run --project MealOptimizerApi --launch-profile http
```

The API listens at `http://localhost:5115`.

### 2. Start the Angular app

In a second terminal:

```powershell
cd frontend
npm ci
npm start
```

Open `http://localhost:4200` in a browser. The Angular app is configured to call the local API. CORS is enabled for the Angular development origin `http://localhost:4200`.

## API

### Health check

```http
GET http://localhost:5115/api/health
```

### Optimize recipes

```http
POST http://localhost:5115/api/optimize
Content-Type: application/json
```

Request body:

```json
{
  "availableIngredients": {
    "Cucumber": 2,
    "Olives": 2,
    "Lettuce": 3,
    "Meat": 6,
    "Tomato": 6,
    "Cheese": 8,
    "Dough": 10
  }
}
```

The endpoint returns the maximum number of people fed, the selected recipe counts, ingredients used, and leftovers. For the assessment inventory, the maximum is 12 people. One optimal result is:

```json
{
  "peopleFed": 12,
  "recipes": {
    "Sandwich": 2,
    "Pasta": 1,
    "Pizza": 2
  },
  "ingredientsUsed": {
    "Meat": 1,
    "Tomato": 5,
    "Cheese": 8,
    "Cucumber": 2,
    "Dough": 10,
    "Olives": 2,
    "Lettuce": 0
  },
  "leftovers": {
    "Meat": 5,
    "Tomato": 1,
    "Cheese": 0,
    "Cucumber": 0,
    "Dough": 0,
    "Olives": 0,
    "Lettuce": 3
  }
}
```

There may be multiple recipe combinations that achieve the same maximum.

## Run backend tests

From the repository root:

```powershell
dotnet test backend/MealOptimizer.slnx
```

## Build the Angular app

```powershell
cd frontend
npm run build
```
## Screenshots

### Ingredient input

![Food Recipe Optimizer ingredient input](docs/screenshots/optimizer-input.png)

### Optimization result

![Food Recipe Optimizer result showing 12 people fed](docs/screenshots/optimizer-result.png)