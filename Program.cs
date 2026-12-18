using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using VillaApi.Data;
using VillaApi.Models.DTO;
using VillaApi.Models;
using VillaApi.Models.DTO.UserDTO;
using VillaApi.Services;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using VillaApi.Models.DTO.VillaDTO;
using VillaApi.Models.DTO.VillaAmenities;

var builder = WebApplication.CreateBuilder(args);

var secret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT secret is not configured.");

var key = Encoding.UTF8.GetBytes(secret);


builder.Services.AddAuthentication(option =>
{
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<VillaCreateDTO, Villa>();
    o.CreateMap<VillaUpdateDTO, Villa>();
    o.CreateMap<VillaDTO,VillaUpdateDTO>();
    o.CreateMap<Villa, VillaDTO>();

    o.CreateMap<User, UserDTO>();

    o.CreateMap<VillaAmenitiesCreateDTO, VillaAmenities>();
    o.CreateMap<VillaAmenitiesUpdateDTO, VillaAmenities>();
    o.CreateMap<VillaAmenitiesDTO, VillaAmenities>();
    o.CreateMap<VillaAmenities,VillaAmenitiesDTO>().ForMember<string?>(dest => dest.VillaName, opt => opt.MapFrom<string?>(src => src.Villa != null ? src.Villa.Name : null));

});


builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultSQLConnection"));
});

var app = builder.Build();
await SeedDataAsync(app);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

static async Task SeedDataAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}