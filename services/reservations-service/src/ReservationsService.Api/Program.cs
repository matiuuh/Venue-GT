using System.Text;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ReservationsService.Api.Data;
using ReservationsService.Api.Middleware;
using ReservationsService.Api.Repositories;
using ReservationsService.Api.Services;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
    ?? throw new InvalidOperationException("Falta la variable de entorno JWT_SECRET");
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? throw new InvalidOperationException("Falta la variable de entorno DATABASE_URL");
var venuesServiceUrl = Environment.GetEnvironmentVariable("VENUES_SERVICE_URL")
    ?? throw new InvalidOperationException("Falta la variable de entorno VENUES_SERVICE_URL");
var port = Environment.GetEnvironmentVariable("PORT") ?? "4003";

builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ReservationsDbContext>(options => options.UseSqlServer(databaseUrl));

builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IReservationService, ReservationService>();

builder.Services.AddHttpClient<IVenuesClient, VenuesClient>(client =>
{
    client.BaseAddress = new Uri(venuesServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
});

// El mapeo por defecto de JwtSecurityTokenHandler reescribe silenciosamente
// claims cortos ("sub", "role") a URIs legacy de XML-schema - hay que
// desactivarlo para poder leer los claims tal cual los emite auth-service.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            RoleClaimType = "role",
            NameClaimType = "sub",
            ClockSkew = TimeSpan.FromSeconds(30),
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = ctx =>
            {
                ctx.HandleResponse();
                ctx.Response.StatusCode = 401;
                ctx.Response.ContentType = "application/json";
                return ctx.Response.WriteAsync("""{"error":"Token no proporcionado o inválido"}""");
            },
            OnForbidden = ctx =>
            {
                ctx.Response.StatusCode = 403;
                ctx.Response.ContentType = "application/json";
                return ctx.Response.WriteAsync("""{"error":"No tienes permisos para realizar esta acción"}""");
            },
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
