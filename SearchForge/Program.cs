using Microsoft.EntityFrameworkCore;
using SearchForge.Components;
using SearchForge.Data;
using SearchForge.Service.Contracts;
using SearchForge.Service.Implementation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SearchForgeContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register the Azure Blob Storage service
builder.Services.AddScoped<IAzureBlobStorageService, AzureBlobStorageService>();
builder.Services.AddScoped<AzureBlobStorageService>();

builder.Services.AddScoped<IAzureTableStorageService, AzureTableStorageService>();
builder.Services.AddScoped<AzureTableStorageService>();

builder.Services.AddScoped<IAzureAISearchService, AzureAISearchService>();
builder.Services.AddScoped<AzureAISearchService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
