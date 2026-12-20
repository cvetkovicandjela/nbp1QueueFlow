using Microsoft.OpenApi.Models;
using QueueFlow.Hubs;
using QueueFlow.Services;
using ServiceStack.Redis;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<HostOptions>(options =>
    options.ShutdownTimeout = TimeSpan.FromSeconds(5));

// Redis konekcija 
string redisHost = builder.Configuration["Redis:Host"] ?? "localhost";
string redisPort = builder.Configuration["Redis:Port"] ?? "6379";
builder.Services.AddSingleton<IRedisClientsManager>(new RedisManagerPool(redisHost + ":" + redisPort));
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<ServiceRepository>();
builder.Services.AddSingleton<TicketRepository>();

// Pub/Sub -> SignalR
builder.Services.AddSignalR();
builder.Services.AddHostedService<QueueSubscriber>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // da u Swagger-u mozemo da unesemo token (dugme Authorize)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        In = ParameterLocation.Header,
        Description = "Unesi token koji dobijes pri prijavi (POST /api/auth/login)"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] { }
        }
    });
});

// CORS za React frontend (SignalR zahteva AllowCredentials, pa se origin mora navesti)
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()));

var app = builder.Build();

// pocetni podaci
DataSeeder.Seed(app.Services.GetRequiredService<AuthService>(),
                app.Services.GetRequiredService<ServiceRepository>());

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "QueueFlow v1");
    options.RoutePrefix = string.Empty;
});

app.MapControllers();
app.MapHub<QueueHub>("/hubs/queue");
app.Run();