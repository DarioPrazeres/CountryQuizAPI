using CountryQuizAPI.Data;
using CountryQuizAPI.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using CountryQuizAPI.Service;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração de Banco de Dados e Serviços
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<OAuthService>();
builder.Services.AddScoped<EmailService>();

builder.Services.AddControllers(); // Para APIs puras
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// 2. Configuração de CORS
var urlFrontEnd = builder.Configuration["Urls:Frontend"];
builder.Services.AddCors(options =>
{

    if (string.IsNullOrWhiteSpace(urlFrontEnd))
        throw new InvalidOperationException("A URL do front-end não está configurada em 'Urls:Frontend'.");

    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(urlFrontEnd)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Importante se o Front enviar Tokens/Cookies
    });
});

// 3. Configuração de Autenticação (JWT + Google/Microsoft)
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey)) throw new Exception("JWT Key is missing");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
})
.AddMicrosoftAccount(options =>
{
    options.ClientId = builder.Configuration["Authentication:Microsoft:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"];
});

var app = builder.Build();

// 4. Execução de Migrations e Seed (Opcional: mover para fora do Program se crescer)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();

    var seederCountry = new CountrySeeder(context);
    var seederCategory = new CategorySeeder(context);
    var seederQuestion = new QuestionSeeder(context);
    var seeder = new DataSeeder(context, seederCountry, seederCategory, seederQuestion);
    await seeder.SeedAllAsync();
}

// 5. Configuração do Pipeline de Requisição (ORDEM CRÍTICA)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowFrontend");

app.UseAuthentication(); // Quem é o usuário?
app.UseAuthorization();  // O que ele pode fazer?

app.MapControllers(); // Mapeia os endpoints da API

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();