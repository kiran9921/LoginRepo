using Core_LoginWebApi.Models;
using Core_LoginWebApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddDbContext<LoginDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCon"));
});

// custom services
builder.Services.AddScoped<IJwtService, JwtService>();
 
// it tells how to validate jwt token
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

// types of API
// 1. Controller based API
// 2. Minimal API

// only used to add minimal api in swagger
//builder.Services.AddEndpointsApiExplorer();



builder.Services.AddSwaggerGen(c =>
{
    // page title
    c.SwaggerDoc("v3", new OpenApiInfo
    {
        Title = "Login API 123",
        Version = "v3"
    });

    // lock settings configuration
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter my token: Bearer {your JWT token}"
    });

    // this will apply login access to all if you login any one lock, if you not use this, we have to login each api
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
        },
    });
});


var app = builder.Build();

// sample minimal API
//app.MapGet("/users", () => { return "Hello"; });


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();   // load swagger index

    // load data for swagger
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v3/swagger.json", "Login api API v3");
    });
}

// redirect from http to https
app.UseHttpsRedirection();  

app.UseAuthentication();    // activate login
app.UseAuthorization();     // activate role base access

app.MapControllers();       

app.Run();
