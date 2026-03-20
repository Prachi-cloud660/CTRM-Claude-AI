using CTRM.Application.Interfaces.Repositories;
using CTRM.Application.Interfaces.Services;
using CTRM.Application.Services;
using CTRM.Infrastructure.Data;
using CTRM.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "CTRM API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new() {
        Description = "JWT Authorization header",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new() {
        { new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" }}, Array.Empty<string>() }
    });
});

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "CTRM_Secret_Key_2024_WhiteHorse!@#";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuer = true, ValidateAudience = true,
            ValidateLifetime = true, ValidateIssuerSigningKey = true,
            ValidIssuer   = builder.Configuration["Jwt:Issuer"]   ?? "CTRM.API",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "CTRM.Web",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// DI - Infrastructure
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<ICompanyRepository,      CompanyRepository>();
builder.Services.AddScoped<ICommodityRepository,    CommodityRepository>();
builder.Services.AddScoped<ICounterpartyRepository, CounterpartyRepository>();
builder.Services.AddScoped<ITradeRepository,        TradeRepository>();
builder.Services.AddScoped<IFCIRepository,          FCIRepository>();
builder.Services.AddScoped<ITransferRepository,     TransferRepository>();
builder.Services.AddScoped<IInvoiceRepository,      InvoiceRepository>();

// DI - Services
builder.Services.AddScoped<ICompanyService,      CompanyService>();
builder.Services.AddScoped<ICommodityService,    CommodityService>();
builder.Services.AddScoped<ICounterpartyService, CounterpartyService>();
builder.Services.AddScoped<ITradeService,        TradeService>();
builder.Services.AddScoped<IFCIService,          FCIService>();
builder.Services.AddScoped<ITransferService,     TransferService>();
builder.Services.AddScoped<IInvoiceService,      InvoiceService>();
builder.Services.AddScoped<IAuthService,         AuthService>();
builder.Services.AddScoped<ILinkCodeService,     LinkCodeService>();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddCors(o => o.AddPolicy("CTRMWeb", p =>
    p.WithOrigins(builder.Configuration["WebApp:BaseUrl"] ?? "https://localhost:7001")
     .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseCors("CTRMWeb");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
