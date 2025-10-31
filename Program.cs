using odm_api.Repositories;
using odm_api.Services;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
var builder = WebApplication.CreateBuilder(args);


// --- AJOUTEZ CETTE PARTIE ---
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { new CultureInfo("en-US") };
    options.DefaultRequestCulture = new RequestCulture("en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// --- FIN DE LA PARTIE À AJOUTER ---



// Forcer Kestrel à écouter sur toutes les interfaces réseau
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5104); //port
});

// Configuration de la base de données
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<ClientRepository>();
builder.Services.AddScoped<MagasinRepository>();
builder.Services.AddScoped<SiteRepository>();
builder.Services.AddScoped<ExportateurRepository>();
builder.Services.AddScoped<LotRepository>();
builder.Services.AddScoped<MouvementStockRepository>();
builder.Services.AddScoped<TransfertLotRepository>();
builder.Services.AddScoped<MouvementStockTypeRepository>();
builder.Services.AddScoped<LotTypeRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<StockRepository>();
builder.Services.AddScoped<CertificationRepository>();
builder.Services.AddScoped<GradeRepository>();
builder.Services.AddScoped<ProduitRepository>();
builder.Services.AddScoped<EmplacementRepository>();


builder.Services.AddControllers();

// --- AJOUTEZ CETTE LIGNE ---
builder.Services.AddLogging();
// --- FIN DE LA LIGNE À AJOUTER ---

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();


app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.MapControllers();
app.Run();



