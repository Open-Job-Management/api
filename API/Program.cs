using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);



string configPath = ResolveConfigPath(args, builder.Configuration, builder.Environment.ContentRootPath);

if (!File.Exists(configPath))
    throw new FileNotFoundException($"Configuration file not found: {configPath}", configPath);

builder.Configuration.AddYamlFile(
    configPath,
    optional: false,
    reloadOnChange: true
);

static string ResolveConfigPath(string[] args, IConfiguration config, string contentRoot)
{
    const string ArgName = "--config-file";

    for (int i = 0; i < args.Length; i++)
    {
        if (args[i] == ArgName)
        {
            if (i + 1 >= args.Length || args[i + 1].StartsWith("--"))
                throw new InvalidOperationException($"{ArgName} was given without a path.");

            return Path.GetFullPath(args[i + 1]);
        }

        if (args[i].StartsWith(ArgName + "=", StringComparison.Ordinal))
        {
            var value = args[i][(ArgName.Length + 1)..];
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"{ArgName} was given without a path.");

            return Path.GetFullPath(value);
        }
    }

    if (config["ConfigFile"] is { Length: > 0 } fromSettings)
        return Path.GetFullPath(fromSettings, contentRoot);

    throw new InvalidOperationException(
        $"Configuration path not specified. Pass {ArgName} <path>, or set ConfigFile in appsettings.json.");
}

static string RequireConfig(IConfiguration config, string key) =>
    config[key] is { Length: > 0 } value
        ? value
        : throw new InvalidOperationException($"Configuration key '{key}' MUST be specified.");










var urls = builder.Configuration
    .GetSection("Api:AvailableFrom")
    .Get<string[]>();

if (urls is null || urls.Length == 0)
    throw new InvalidOperationException("At least ONE Api:AvailableFrom MUST be specified.");

builder.WebHost.UseUrls(urls);










builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
        // options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();










const string SwaggerDocName = "v7";

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(SwaggerDocName, new OpenApiInfo
    {
        Title = "Open Job Management API",
        Version = SwaggerDocName
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT access token (Swagger UI adds the 'Bearer ' prefix)",
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});










var jwtIssuer = RequireConfig(builder.Configuration, "JWT:ValidIssuer");
var jwtAudiencePrefix = RequireConfig(builder.Configuration, "JWT:ValidAudiencePrefix");
var jwtSecretBytes = Encoding.UTF8.GetBytes(RequireConfig(builder.Configuration, "JWT:SecretKey"));

if (jwtSecretBytes.Length < 32)
    throw new InvalidOperationException("JWT:SecretKey MUST be at least 32 bytes for HS256.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudiencePrefix + "/access",
            IssuerSigningKey = new SymmetricSecurityKey(jwtSecretBytes)
        };
    });
builder.Services.AddAuthorization();










builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownProxies.Add(IPAddress.Parse("127.0.0.1"));
});










var corsOrigins = builder.Configuration
    .GetSection("Api:CORS:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(corsOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});










builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Logging.SetMinimumLevel(LogLevel.Warning);










var app = builder.Build();

app.UseForwardedHeaders();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint($"/swagger/{SwaggerDocName}/swagger.json", $"Open Job Management API {SwaggerDocName}");
});

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapFallback(() => Results.NotFound(new
{
    error = "Not Found",
    message = "The requested endpoint does not exist.",
    statusCode = 404
}));

app.Run();
