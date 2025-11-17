//using ecommerce_dotnet_api.Data;
//using ecommerce_dotnet_api.Extensions;
//using ecommerce_dotnet_api.Helpers;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);
//var configuration = builder.Configuration;

//// -----------------------------------------------------
//// Database
//// -----------------------------------------------------
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

//// -----------------------------------------------------
//// Identity
//// -----------------------------------------------------
//builder.Services
//    .AddIdentity<IdentityUser, IdentityRole>()
//    .AddEntityFrameworkStores<AppDbContext>()
//    .AddDefaultTokenProviders();

//// -----------------------------------------------------
//// JWT Authentication
//// -----------------------------------------------------
//var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,
//        ValidIssuer = jwtSettings.Issuer,
//        ValidAudience = jwtSettings.Audience,
//        IssuerSigningKey = new SymmetricSecurityKey(
//            Encoding.UTF8.GetBytes(jwtSettings.Key)
//        )
//    };
//});




//// -----------------------------------------------------
//// AutoMapper
//// -----------------------------------------------------
//builder.Services.AddAutoMapper(typeof(Program));

//// -----------------------------------------------------
//// Custom DI (your structure)
//// -----------------------------------------------------
//builder.Services.RegisterRepositories();
//builder.Services.RegisterServices();

//// -----------------------------------------------------
//// Controllers
//// -----------------------------------------------------
//builder.Services.AddControllers();

//// -----------------------------------------------------
//// Swagger (you said you want no swagger, so comment out)
//// -----------------------------------------------------
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// -----------------------------------------------------
//// Middleware
//// -----------------------------------------------------
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}


//app.UseHttpsRedirection();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//app.Run();

//-------------------------------


using ecommerce_dotnet_api.Data;
using ecommerce_dotnet_api.Extensions;
using ecommerce_dotnet_api.Helpers;
using ecommerce_dotnet_api.Interfaces;
using ecommerce_dotnet_api.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// -----------------------------------------------------
// Database
// -----------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// -----------------------------------------------------
// Identity
// -----------------------------------------------------
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// -----------------------------------------------------
// JWT Authentication
// -----------------------------------------------------
var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();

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
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.Key)
        )
    };
});

// -----------------------------------------------------
// AutoMapper
// -----------------------------------------------------
builder.Services.AddAutoMapper(typeof(Program));

// -----------------------------------------------------
// Custom DI (Repositories / Services)
// -----------------------------------------------------
builder.Services.RegisterRepositories();
builder.Services.RegisterServices();

// -----------------------------------------------------
// Controllers + Newtonsoft JSON
// -----------------------------------------------------
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling =
            Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    });
////////////////////////////////////////////////////////////
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddSingleton(resolver =>
    resolver.GetRequiredService<Microsoft.Extensions.Options.IOptions<JwtSettings>>().Value);

builder.Services.AddScoped<IAuthService, AuthService>();





// -----------------------------------------------------
// Swagger + JWT Auth button
// -----------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Ecommerce API",
        Version = "v1"
    });

    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token like: Bearer {token}"
    });

    option.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] {}
        }
    });
});

var app = builder.Build();

// -----------------------------------------------------
// Middleware Pipeline
// -----------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
