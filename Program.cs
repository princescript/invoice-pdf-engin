using RazorLight;
using server.Services;
using server.Services.Renderers;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<MasterService>();

builder.Services.AddSingleton<RazorLightEngine>(_ =>
    new RazorLightEngineBuilder()
        .UseMemoryCachingProvider()
        .Build()
);
builder.Services.AddScoped<IQrCodeService, QrCodeService>();


// Register all renderers as IInvoiceRenderer
builder.Services.AddScoped<InvoicePaginator>();

builder.Services.AddScoped<IInvoiceRenderer, A4InvoiceRenderer>();
builder.Services.AddScoped<IInvoiceRenderer, Thermal80mmRenderer>();
builder.Services.AddScoped<IInvoiceRenderer, CompactInvoiceRenderer>();

// Register factory (will receive all IInvoiceRenderer instances via IEnumerable)
builder.Services.AddScoped<InvoiceRendererFactory>();

// Add controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();