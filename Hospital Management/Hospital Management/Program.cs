using APIKanini.Service;
using Hospital_Management.Data;
using Hospital_Management.Interface;
using Hospital_Management.Interfaces;
using Hospital_Management.Models;
using Hospital_Management.Repository;
using Hospital_Management.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();

// DbContext
builder.Services.AddDbContext<HospitalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NewConn")));

// =======================================================
// 🔹 Register repositories & services properly
// =======================================================

// Doctors
builder.Services.AddScoped<IHospitalAPI<Doctor>, DoctorRepository>();
builder.Services.AddScoped<DoctorService>();

// Hospitals
builder.Services.AddScoped<IHospitalAPI<Hospital>, HospitalRepository>();
builder.Services.AddScoped<HospitalService>();

// Patients
builder.Services.AddScoped<IHospitalAPI<Patient>, PatientRepository>();
builder.Services.AddScoped<PatientService>();


// Register Repositories
builder.Services.AddScoped<IHospitalAPI<User>, UserRepository>();
builder.Services.AddScoped<IUser, UserRepository>();

// Register UserService
builder.Services.AddScoped<UserService>();

// ✅ Register PasswordHasher
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();


// Token + Auth
builder.Services.AddScoped<IToken, TokenService>();
builder.Services.AddScoped<IUser, UserRepository>();

// =======================================================
// 🔹 JWT Authentication
// =======================================================
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RoleClaimType = ClaimTypes.Role,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            )
        };
    });

// =======================================================
// 🔹 Swagger with JWT support
// =======================================================
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hospital Management",
        Version = "v1"
    });

    // 🔑 Add JWT Bearer definition
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token.\nExample: Bearer eyJhbGciOiJIUzI1..."
    });

    // 🔑 Add Security Requirement
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }

            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", Policy =>
    {
        Policy.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

// =======================================================
// 🔹 Configure middleware
// =======================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hospital Management v1");
        c.RoutePrefix = "swagger"; // Swagger available at /swagger
    });
}
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseCors("AllowAngular");
app.MapControllers();

app.Run();
