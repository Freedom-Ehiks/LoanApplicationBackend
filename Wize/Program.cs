using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Serilog;
using System.Text;
using Wize.DataContext;
using Wize.Interface;
using Wize.Services;
using Wize.Services.AuthServices;

var builder = WebApplication.CreateBuilder(args);

// 1. Setup logging with Serilog
builder.Host.UseSerilog((ctx, lc) => lc
    .WriteTo.Console()
    .ReadFrom.Configuration(ctx.Configuration));

// 2. Add services to the container

// -- Database Context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -- Dependency Injection (DI) for Services
builder.Services.AddScoped<ILoanApplicationService, LoanApplicationService>();
builder.Services.AddScoped<ICustomerApplicationService, CustomerAppliationService>();
builder.Services.AddScoped<JwtService>();
// TODO: Add other services here if needed, e.g. builder.Services.AddScoped<ILoanService, LoanService>();

// -- AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// ✅ 4. CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
// -- FluentValidation
// -- FluentValidation
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();


// -- Authentication (JWT Bearer)
var jwtConfig = builder.Configuration.GetSection("JwtConfig");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    //var jwtKey = builder.Configuration["Jwt:Key"];
    //if (string.IsNullOrEmpty(jwtKey))
    //    throw new Exception("JWT Key is missing in configuration.");
    var Jwt = jwtConfig["Key"];
    if (string.IsNullOrWhiteSpace(Jwt))
        throw new Exception("JWT Key is missing in configuration.");

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtConfig["Issuer"],
        ValidAudience = jwtConfig["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Jwt)),
        ClockSkew = TimeSpan.Zero
    };
});

// -- Authorization
builder.Services.AddAuthorization();

// -- Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Wize Loan API",
        Version = "v1",
        Description = "API for Loan Application resources",
        Contact = new OpenApiContact
        {
            Name = "Ehika Freedom",
            Email = "freedomehika1@email.com"
        }
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        Description = "Enter 'Bearer' [space] and then your valid token."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// 3. Configure the HTTP request pipeline

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Loan API v1");
    });
}

app.UseHttpsRedirection();

// Must come before UseAuthorization
app.UseRouting();

app.UseAuthentication(); // 🔥 Important: Authentication must come BEFORE Authorization
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => "Welcome to the Loan API 🚀");

app.Run();
