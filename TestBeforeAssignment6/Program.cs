using Google.GenAI;
using Microsoft.Extensions.AI;
using TestBeforeAssignment6.Interface;
using TestBeforeAssignment6.Services;

var builder = WebApplication.CreateBuilder(args);

// Registracija MVC-a
builder.Services.AddControllersWithViews();

// Ucitavanje Gemini API kljuca
var apiKey = builder.Configuration["Gemini:ApiKey"];

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException(
        "Gemini API key is missing.");
}

// Ucitavanje Gemini modela
var model = builder.Configuration["Gemini:Model"]
    ?? "gemini-3.5-flash-lite";

// Registracija Gemini klijenta
builder.Services.AddSingleton<IChatClient>(sp =>
{
    return new Google.GenAI.Client(apiKey: apiKey)
        .AsIChatClient(model);
});

// Registracija servisa
builder.Services.AddScoped<IAiService, AiService>();

builder.Services.AddScoped<IDecisionService, DecisionService>();

builder.Services.AddScoped<ICustomerRequestService, CustomerRequestService>();

var app = builder.Build();

// Obrada gresaka
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(handler => handler.Run(context => context.Response.WriteAsync("An unexpected error occurred.")));
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Podrazumevana ruta
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CustomerRequest}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
