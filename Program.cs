using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiDespensa.Api.Data;
using MiDespensa.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// =========================================================
// CONFIGURACIÓN DIRECTA (A prueba de fallos)
// =========================================================

// 1. Cadena de conexión directa a Docker
var connectionString = "Server=localhost,1433;Database=MiDespensa;User Id=sa;Password=MiDespensa123!;TrustServerCertificate=True;";
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(connectionString));

// 2. Llave JWT directa
var jwtKey = "ESTA_ES_UNA_CLAVE_SUPER_SECRETA_Y_LARGA_PARA_EL_TOKEN_12345";

// =========================================================

// Inyectar Servicios
builder.Services.AddScoped<TokenService>();
builder.Services.AddControllers();

// Configurar Swagger con soporte para JWT (Muestra el botón Authorize)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingresa el token JWT sin la palabra 'Bearer'. Ejemplo: eyJhbGciOi..."
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Configurar Autenticación JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "MiDespensa",
            ValidAudience = "MiDespensaUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Permitir CORS
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

//  BLOQUE PARA CAPTURAR Y MOSTRAR EL ERROR 500 EN CONSOLA 
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n==================================================");
        Console.WriteLine("¡ERROR DETECTADO EN LA API!");
        Console.WriteLine(ex.ToString());
        Console.WriteLine("==================================================\n");
        Console.ResetColor();
        throw;
    }
});
//  FIN DEL BLOQUE 

// Configurar Swagger en la ruta /docs
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MiDespensa API v1");
    c.RoutePrefix = "docs";
});

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();