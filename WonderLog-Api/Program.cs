using FluentValidation;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog;
using System.Reflection;
using System.Reflection;
using System.Text;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Services;
using WonderLog.Application.Services.Implementation;
using WonderLog.Domain;
using WonderLog.Infrastructure;
using WonderLog.Infrastructure.Settings;
using WonderLog.Persistance;
using WonderLog_Api.ExceptionHandling;
using WonderLog_Api.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Globalni exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:7277")
              .AllowAnyHeader()
              .AllowAnyMethod();
        policy.WithOrigins("https://wanderlog-app-production.up.railway.app/")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection(nameof(MongoDbSettings)));
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(nameof(JwtSettings)));
builder.Services.Configure<MailSettings>(
    builder.Configuration.GetSection(nameof(MailSettings)));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
    ?? throw new InvalidOperationException("JwtSettings nije konfigurisan.");
var key = Encoding.UTF8.GetBytes(jwtSettings.Key);


//repozitorijumi 
builder.Services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
builder.Services.AddSingleton<WonderLogDbContext>();

builder.Services.AddSingleton<IAccountRepository, AccountRepository>();
builder.Services.AddSingleton<ITripRepository, TripRepository>();
builder.Services.AddSingleton<IDestinationRepository, DestinationRepository>();
builder.Services.AddSingleton<IItineraryItemsRepository, ItineraryItemsRepository>();
builder.Services.AddSingleton<IDailyEntryRepository, DailyEntryRepository>();
builder.Services.AddSingleton<IExpensesRepository, ExpensesRepository>();
builder.Services.AddSingleton<ILikeRepository, LikeRepository>();
builder.Services.AddSingleton<ICommentRepository, CommentRepository>();
builder.Services.AddSingleton<IReportRepository, ReportRepository>();

builder.Services.AddHttpClient<IGeocodingService, NominatimGeocodingService>();
builder.Services.AddHttpClient<IExchangeRateCacheRepository, ExchangeRateCacheRepository>();
builder.Services.AddScoped<IPhotoProcessingService, PhotoProcessingService>();


//servisi
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IMailService, MailService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(
        typeof(WonderLog.Application.AssemblyReference).Assembly
    ).AddOpenBehavior(typeof(ValidationBehavior<,>))
);

builder.Services.AddValidatorsFromAssemblyContaining<CreateTripCommandValidator>();
//builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddMediatR(cfg =>
{
    cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxODE0MDU0NDAwIiwiaWF0IjoiMTc4MjU5MDAwMyIsImFjY291bnRfaWQiOiIwMTlmMGFhNDcxMWM3NjQxYTIyNDlkNTcwZjRjNDgwZSIsImN1c3RvbWVyX2lkIjoiY3RtXzAxa3c1YTlwYmsxOXphd2twcmRiczIyNjI4Iiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.R9PXIQXjGwkP0QOhqW0RzZ8ca49w8liLx1XhmgKmBUrc_hfvIQPX0rxLkJhqWIqR-LfxQATNs49dvII4fPgMiboRl-ahpTuIL4HpFZG-deVC-PNeV7fDXicjhKTAs9OCufkOMkBt8Yd_30DuBB2I149M8U2-xaUMpdSeQCHrJdS2NVg9PbiX9q6EAOYdPeK3GIRS1OCM4fOjRuYWO1BYTJqSmNd3X5x24LLEuwaMvuSUaOFRTo2aqr8o37fI9VCJqRB79Q1qPgTGD39QxZr9o_-d2OvGaI-ENVQ11ncrxAnP4ic4WyIOasfkNNUzrQ68wTAOYDCfzNOalI5mD-1YlA";
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddSwaggerGen(options =>
{
    var applicationXmlPath = Path.Combine(AppContext.BaseDirectory, "WonderLog.Application.xml");
    if (File.Exists(applicationXmlPath))
        options.IncludeXmlComments(applicationXmlPath);
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();

app.UseRouting();
app.UseDeviceClassifier();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseCors("AllowBlazor"); // pre UseAuthorization
app.UseAuthorization();



var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath); // ne baca grešku ako folder već postoji

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

app.MapControllers();
app.Run();
Log.CloseAndFlush();