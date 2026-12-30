using Microsoft.AspNetCore.RateLimiting;
using EMS.API.Data;
using EMS.API.Services;
using EMS.API.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


var dir=Environment.GetEnvironmentVariable("EMS_DATA") ?? "data";
Directory.CreateDirectory(dir);
var sql=Environment.GetEnvironmentVariable("EMS_SQLSERVER");
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<AppDbContext>(o=>{
    if(string.IsNullOrEmpty(sql)) o.UseSqlite($"Data Source={Path.Combine(dir,"directory.db")}");
    else o.UseSqlServer(sql);
});
var keyFile=Path.Combine(dir,"jwt.key");
if(!File.Exists(keyFile)) File.WriteAllText(keyFile,Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64)));
var key=File.ReadAllText(keyFile);
builder.Configuration["Jwt:Key"]=key;
builder.Configuration["Jwt:Audience"]="directory";
builder.Configuration["Jwt:Issuer"]="ems";
builder.Configuration["Jwt:ExpiryHours"]="8";
builder.Services.AddRateLimiter(o=>{
    o.RejectionStatusCode=429;
    o.AddFixedWindowLimiter("auth", opt=>{opt.PermitLimit=90;opt.Window=TimeSpan.FromMinutes(1);});
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ================= SERVICES =================
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<EmployeeService>();

// ================= CONTROLLERS =================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ================= SWAGGER =================
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "EMS API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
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
            new string[] {}
        }
    });
});


var app=builder.Build();
using(var scope=app.Services.CreateScope()){
    var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health",()=>Results.Ok(new {status="ok"}));
app.MapControllers();
app.Run();
