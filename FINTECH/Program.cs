using FINTECH.Data;

using FINTECH.Model;
using FINTECH.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();

// IHttpClientFactory
builder.Services.AddHttpClient("FintechApi", client =>
{
client.BaseAddress = new Uri("https://localhost:7084"); // your API base URL
});
builder.Services.AddEndpointsApiExplorer(); // Required for Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Fintech API", Version = "v1" });

    // JWT Authentication in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your JWT token"
    });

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

// Configure SQLite connection
builder.Services.AddDbContext<FintechDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add Authentication & JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// Add Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireContributor", policy => policy.RequireRole("Contributor"));
    options.AddPolicy("RequireReader", policy => policy.RequireRole("Reader"));
});

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FintechDbContext>();
    db.Database.EnsureCreated();

    // Seed Users
    // Seed Users with Email and PasswordHash
    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new User
            {
                Username = "admin",
                Email = "admin@fintech.com",
                Password = "Admin123!",
                Role = "Admin"
            },
            new User
            {
                Username = "contributor",
                Email = "contrib@fintech.com",
                Password = "Contrib123!",
                Role = "Contributor"
            },
            new User
            {
                Username = "reader",
                Email = "reader@fintech.com",
                Password= "jnhjh",
                Role = "Reader"
            }
        );
        db.SaveChanges();
    }

    //  Seed Accounts
    if (!db.Accounts.Any())
    {
        var adminUser = db.Users.First(u => u.Role == "Admin");
        var contribUser = db.Users.First(u => u.Role == "Contributor");

        db.Accounts.AddRange(
            new Account
            {
                UserId = adminUser.Id,
                Currency = "USD",
                Balance = 10000
            },
            new Account
            {
                UserId = contribUser.Id,
                Currency = "EUR",
                Balance = 5000
            }
        );
        db.SaveChanges();
    }

    // Seed Transactions
    if (!db.Transactions.Any())
    {
        var acc1 = db.Accounts.First(a => a.UserId == db.Users.First(u => u.Role == "Admin").Id);
        var acc2 = db.Accounts.First(a => a.UserId == db.Users.First(u => u.Role == "Contributor").Id);


        db.Transactions.AddRange(
            new Transaction
            {
                AccountId = acc1.Id,
                Amount = 1500,
                Type = "Deposit",
                Timestamp = DateTime.UtcNow
            },
            new Transaction
            {
                AccountId = acc1.Id,
                Amount = 500,
                Type = "Withdraw",
                Timestamp = DateTime.UtcNow
            },
            new Transaction
            {
                AccountId = acc2.Id,
                Amount = 2000,
                Type = "Deposit",
                Timestamp = DateTime.UtcNow
            },
            new Transaction
            {
                AccountId = acc2.Id,
                Amount = 300,
                Type = "Transfer",
                Timestamp = DateTime.UtcNow
            }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
   
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FinTech API V1");
    c.RoutePrefix = string.Empty; // Swagger UI at root: https://localhost:5001/
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();
app.Run();
