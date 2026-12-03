using MealOptimizerApi;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddSingleton<RecipeOptimizer>();
var app = builder.Build();
app.UseCors("AllowAngular");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};



app.MapGet("/api/health",()=>
Results.Ok(new {message ="Connected to the food Recipe Optimizer API" }));

app.MapPost("/api/optimize", (
    OptimizeRequest request,
    RecipeOptimizer optimizer) =>
{
    if (request.AvailableIngredients.Values.Any(quantity => quantity < 0))
    {
        return Results.BadRequest(new
        {
            error = "Ingredient quantities cannot be negative."
        });
    }

    var result = optimizer.Optimize(request.AvailableIngredients);
    return Results.Ok(result);
});

app.Run();


