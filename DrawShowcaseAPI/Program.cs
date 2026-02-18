using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Repositories;
using DrawShowcaseAPI.Repositories.Interfaces;
using DrawShowcaseAPI.Service;
using DrawShowcaseAPI.Service.Interfaces;
using DrawShowcaseAPI.Users;
using DrawShowcaseAPI.Users.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ArtDbContext>(opts => {
    opts.UseSqlServer(builder.Configuration.GetConnectionString("DrawShowcaseConnection"));
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddControllers();

builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<IArtRepository, ArtRepository>();
builder.Services.AddScoped<ICategoryArtistRepository, CategoryArtistRepository>();
builder.Services.AddScoped<ICategoryArtRepository, CategoryArtRepository>();
builder.Services.AddScoped<IArtistService, ArtistService>();
builder.Services.AddScoped<IArtService, ArtService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddScoped<ILoginService, LoginService>();

builder.Services.AddIdentity<Account, IdentityRole>(options => {
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
}).AddEntityFrameworkStores<ArtDbContext>();

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = 
    options.DefaultScheme = 
    options.DefaultForbidScheme = 
    options.DefaultChallengeScheme =
    options.DefaultSignInScheme = 
    options.DefaultSignOutScheme = JwtBearerDefaults.AuthenticationScheme;  
}).AddJwtBearer(options => {
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters {  
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey (
            System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]!))
    };
});

var app = builder.Build();


// Configure the HTTP request pipeline.
    // if (app.Environment.IsDevelopment()) {
    //     // app.UseSwagger();
    //     // app.UseSwaggerUI();
    // }

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
