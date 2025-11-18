using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SpecializationService.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string ConStr = builder.Configuration.GetConnectionString("InventoryConStr");
builder.Services.AddDbContext<SpecialDbContext>(options => options.UseSqlServer(ConStr));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

                .AddJwtBearer(Options =>

                {

                    Options.RequireHttpsMetadata = false;

                    Options.SaveToken = true;

                    Options.TokenValidationParameters = new TokenValidationParameters()

                    {

                        ValidateIssuer = true,

                        ValidateAudience = true,

                        ValidateLifetime = true,

                        ClockSkew = TimeSpan.Zero,

                        ValidAudience = builder.Configuration["Jwt:Audience"],

                        ValidIssuer = builder.Configuration["Jwt:Issuer"],

                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))

                    };

                });
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();