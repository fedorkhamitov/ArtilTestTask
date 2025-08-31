using System.Reflection;
using EntitiesApp.Application;
using EntitiesApp.Infrastructure;
using EntitiesApp.Infrastructure.Services;
using Microsoft.OpenApi.Models;

/* -------------------- BUILDER -------------------- */
var builder = WebApplication.CreateBuilder(args);

// CORS для React приложения
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",    // React dev server
                "https://localhost:3000",   // React dev server HTTPS
                "http://localhost:5173",    // Vite dev server
                "https://localhost:5173"    // Vite dev server HTTPS
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithExposedHeaders(
                "X-Total-Count", 
                "X-Page", 
                "X-Page-Size", 
                "X-Total-Pages");
    });
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Artil TestTask API",
        Description = "API books",
        TermsOfService = new Uri("https://example.com/terms"),
        Contact = new OpenApiContact
        {
            Name = "Support",
            Email = "support@example.com"
        }
    });
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
    
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    
    if (File.Exists(xmlPath))
    {
        opt.IncludeXmlComments(xmlPath);
    }
    else
    {
        Console.WriteLine($"XML documentation file not found: {xmlPath}");
    }
});

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddAuthorization();

/* -------------------- APPLICATION -------------------- */
var app = builder.Build();

// CORS
app.UseCors("ReactApp");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Books API v1");
        c.RoutePrefix = string.Empty;
    });
    
    app.MapGet("/", () => Results.Redirect("/swagger"));
    
    // Инициализация БД
    using var scope = app.Services.CreateScope();
    var dbInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await dbInitializer.InitializeAsync(100000, 10000);
}

//app.UseHttpsRedirection();
app.MapControllers();

app.Run();