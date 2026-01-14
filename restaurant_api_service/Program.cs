using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RestauranteAPI.Repositories;
using RestauranteAPI.Services;
using PetPalApp.Business.Interfaces; 
using PetPalApp.Business.Services;
using PetPalApp.Domain.Entities; // Asegúrate de que este namespace apunte a tu clase User

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("RestauranteDB");

// --- 1. REGISTRO DE SERVICIOS ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PetPal API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando el esquema Bearer. Ejemplo: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

builder.Services.AddScoped<IPlatoPrincipalRepository, PlatoPrincipalRepository>();
builder.Services.AddScoped<IPostreRepository, PostreRepository>();
builder.Services.AddScoped<IBebidaRepository, BebidaRepository>();
builder.Services.AddScoped<IComboRepository, ComboRepository>();
builder.Services.AddScoped<IPlatoPrincipalService, PlatoPrincipalService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
       options.TokenValidationParameters = new TokenValidationParameters {
         ValidateIssuer = true,
         ValidateAudience = true,
         ValidateLifetime = true,
         ValidateIssuerSigningKey = true,
         ValidIssuer = builder.Configuration["JWT:Issuer"],
         ValidAudience = builder.Configuration["JWT:Audience"],
         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
       };
    });

// --- 2. CONSTRUCCIÓN DE LA APP ---

var app = builder.Build();

// --- NUEVO: SECCIÓN DE SEEDING (Punto 13) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // IMPORTANTE: Asegúrate de que 'RestauranteContext' sea el nombre de tu clase DBContext
        var context = services.GetRequiredService<RestauranteContext>(); 
        
        if (!context.Users.Any())
        {
            context.Users.Add(new User 
            { 
                UserName = "admin", 
                Email = "admin@petpal.com", 
                Password = "admin123", // Contraseña inicial de desarrollo
                Role = "Admin" 
            });
            context.SaveChanges();
            Console.WriteLine("Seed: Usuario administrador creado con éxito.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error al crear el seed: " + ex.Message);
    }
}

// --- 3. MIDDLEWARES ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // 1º ¿Quién eres?
app.UseAuthorization();  // 2º ¿Qué puedes hacer?

app.MapControllers();

app.Run();