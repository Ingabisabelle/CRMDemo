using Application.Services.Customers;
using Web.Components;
using Application.Services.Campaigns;
using Infrastructure.DependencyInjection;
using Application.Services.SupportTickets;
using MudBlazor.Services;
using Application.Services.Identitys;
using Application.Services.Identity;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMudServices();

// Add Identity services
builder.Services.AddIdentity<User, IdentityRole<int>>()
    .AddEntityFrameworkStores<Infrastructure.Data.ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Dependency Injection for Infrastructure Layer
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register Application Services
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICampaignService, CampaignService>();   
builder.Services.AddScoped<ISupportTicketService, SupportTicketService>();
builder.Services.AddScoped<IIdentityService, IdentityService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
