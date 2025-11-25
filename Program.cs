using Microsoft.Win32;
using OpenAI;
using PokemonAPI_Solution.Configurations;
using PokemonAPI_Solution.Interfaces;
using PokemonAPI_Solution.Services;
using PokePokemonAPI_SolutionmonApi.Extensions;
using PokePokemonAPI_SolutionmonApi.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Add Swagger with XML documentation
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new() { Title = "Pokemon API", Version = "v1" });

//    // Include XML comments for API documentation
//    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
//    var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFile);
//    c.IncludeXmlComments(xmlPath);
//});

// Add memory cache
builder.Services.AddMemoryCache();



// Configure HttpClient for OpenAI
//builder.Services.AddHttpClient<OpenAIClient>((sp, client) =>
//{
//    var configuration = sp.GetRequiredService<IConfiguration>();
//    var apiKey = configuration["OpenAI:ApiKey"] ??
//        throw new InvalidOperationException("OpenAI:ApiKey is not configured");

//    client.BaseAddress = new Uri("https://api.openai.com/v1/");
//    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
//});







/// Register services
//builder.Services.AddScoped<IPokemonService, PokemonService>();
//builder.Services.AddScoped<IAIStoryService, AIStoryService>();
//builder.Services.AddScoped<IPokemonService, PokemonService>();
builder.Services.AddHttpClient<IPokemonService, PokemonService>();
// Bind configuration
builder.Services.Configure<PokeApiConfig>(builder.Configuration.GetSection("PokeApi"));
builder.Services.Configure<CachingConfig>(builder.Configuration.GetSection("Caching"));

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

//builder.Services.ConfigureHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Pokemon API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
