 using AspNetCore.Identity.MongoDbCore.Models;
using BLL.Factories;
using BLL.Flyweights;
using BLL.Interfaces;
using BLL.Mappers;
using BLL.Observers;
using BLL.Services;
using DLL.Documents;
using DLL.Interfaces;
using DLL.Repositories;
using DLL.Seeder;
using Domain.Context;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using System.Security.Claims;
using Zhereb2.Models;
using Zhereb2.Validators;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddValidatorsFromAssemblyContaining<PetValidator>();
builder.Services.AddAutoMapper(typeof(MappingProfile));

var mongoConnectionString = builder.Configuration["MongoDb:ConnectionString"]!;
var mongoDatabaseName = builder.Configuration["MongoDb:DatabaseName"]!;

builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoConnectionString));
builder.Services.AddSingleton<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(mongoDatabaseName));
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddScoped<IRepository<PetDocument, Pet>, PetRepository>();
builder.Services.AddScoped<IRepository<VeterinarianDocument, Veterinarian>, VetRepository>();
builder.Services.AddScoped<IRepository<MedicalCardEntryDocument, MedicalCardEntry>, EntryRepository>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IVetService, VetService>();
builder.Services.AddSingleton<IPetBreedFlyweightFactory, PetBreedFlyweightFactory>();
builder.Services.AddScoped<MedicalCardEntryFactory, ScheduledEntryFactory>();
builder.Services.AddScoped<MedicalCardEntryFactory, EmergencyEntryFactory>();
builder.Services.AddScoped<MedicalCardEntryFactory, VaccinationEntryFactory>();
builder.Services.AddScoped<IEntryObserver, EmergencyAlertObserver>();
builder.Services.AddScoped<IEntryObserver, VaccinationReminderObserver>();
builder.Services.AddScoped<IEntryObserver, AuditLogObserver>();
builder.Services.AddScoped<IEntryService, EntryService>();

var key = builder.Configuration["Jwt:Key"];

builder.Services.AddIdentity<User, MongoDbIdentityRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = false;
})
    .AddMongoDbStores<User, MongoDbIdentityRole, string>(
        mongoConnectionString,
        mongoDatabaseName
    )
    .AddDefaultTokenProviders();

builder.Services.AddScoped<RefreshTokenRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(key)
        ),
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbSeeder.SeedRolesAsync(services);
    await DbSeeder.SeedAdminUserAsync(services, builder.Configuration);
}

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
public partial class Program { }